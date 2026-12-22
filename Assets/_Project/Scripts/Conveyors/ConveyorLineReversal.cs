using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13C.3, Decision 4: "Serbest konveyörlerde kullanıcı yönü manuel olarak
    /// değiştirebilmeli.") Atomically reverses an entire player-built line — every segment's
    /// own ConveyorSegment.ReverseOwnDirection() swap plus the whole chain's SetNextReceiver
    /// re-wiring, or nothing at all. Deliberately restricted to a FREE line (neither end
    /// currently wired to any machine/feeder/storage/other line) — a connected line's
    /// direction is already fully determined by what it's plugged into (Decision 4's
    /// "otomatik yön belirleme"), and reversing one end of a live connection without also
    /// rewiring the thing on the other side would silently break it, which this class refuses
    /// outright rather than attempt.
    ///
    /// All validation happens before anything is mutated — TryReverseLine either performs
    /// every step or none of them, matching this project's existing "critical operations are
    /// one atomic method" principle (see MachineController.TryAcceptInput,
    /// OrderManager.TryCompleteOrder for the same shape elsewhere).
    /// </summary>
    public static class ConveyorLineReversal
    {
        /// <summary>Pure/testable core: takes the line's own segments and the scene's full
        /// connectable list rather than querying either itself.</summary>
        public static bool TryReverseLine(IReadOnlyList<ConveyorSegment> lineSegments,
            IEnumerable<IConveyorConnectable> allConnectables, out string failureReason)
        {
            failureReason = "";

            if (lineSegments == null || lineSegments.Count == 0)
            {
                failureReason = "Hat bulunamadı.";
                return false;
            }

            foreach (ConveyorSegment segment in lineSegments)
            {
                if (segment.IsOccupied)
                {
                    failureReason = "Üzerinde ürün bulunan bir hattın yönü değiştirilemez.";
                    return false;
                }
            }

            var segmentSet = new HashSet<ConveyorSegment>(lineSegments);

            // Walk each segment's own Output once: it must point either to nothing (the
            // line's open tail end) or to exactly one other segment already in this same
            // line. Anything else (a real machine/feeder/storage, or another line entirely)
            // means this line isn't "free" — Decision 4 restricts manual reversal to free
            // lines only.
            var nextInLine = new Dictionary<ConveyorSegment, ConveyorSegment>();
            ConveyorSegment tail = null;
            foreach (ConveyorSegment segment in lineSegments)
            {
                MonoBehaviour target = null;
                foreach (ConveyorConnectionPoint point in segment.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output)
                    {
                        target = point.ConnectedTarget;
                    }
                }

                if (target == null)
                {
                    if (tail != null)
                    {
                        failureReason = "Hat bozuk: birden fazla açık uç var.";
                        return false;
                    }

                    tail = segment;
                }
                else if (target is ConveyorSegment targetSegment && segmentSet.Contains(targetSegment))
                {
                    nextInLine[segment] = targetSegment;
                }
                else
                {
                    failureReason = "Bu hat mevcut ekipmana bağlı — sadece serbest hatların yönü değiştirilebilir.";
                    return false;
                }
            }

            if (tail == null)
            {
                failureReason = "Hat bozuk: açık uç bulunamadı.";
                return false;
            }

            var targetedWithinLine = new HashSet<ConveyorSegment>(nextInLine.Values);
            ConveyorSegment head = null;
            foreach (ConveyorSegment segment in lineSegments)
            {
                if (targetedWithinLine.Contains(segment))
                {
                    continue;
                }

                if (head != null)
                {
                    failureReason = "Hat bozuk: birden fazla baş segment var.";
                    return false;
                }

                head = segment;
            }

            if (head == null)
            {
                failureReason = "Hat bozuk: döngüsel bir zincir, baş segment yok.";
                return false;
            }

            // The other half of "free": nothing OUTSIDE this line may already feed the head's
            // input (its own line-mates are fine — that's just the normal internal chain).
            foreach (IConveyorConnectable connectable in allConnectables)
            {
                if (connectable is ConveyorSegment ownSegment && segmentSet.Contains(ownSegment))
                {
                    continue;
                }

                if (connectable == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint point in connectable.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output && ReferenceEquals(point.ConnectedTarget, head))
                    {
                        failureReason = "Bu hat mevcut ekipmandan besleniyor — sadece serbest hatların yönü değiştirilebilir.";
                        return false;
                    }
                }
            }

            var ordered = new List<ConveyorSegment>(lineSegments.Count);
            ConveyorSegment current = head;
            int guard = 0;
            while (current != null && guard++ <= lineSegments.Count)
            {
                ordered.Add(current);
                nextInLine.TryGetValue(current, out current);
            }

            if (ordered.Count != lineSegments.Count)
            {
                failureReason = "Hat bozuk: zincir tüm segmentleri kapsamıyor.";
                return false;
            }

            // Every check above only read state — nothing is mutated until this point, so a
            // refusal anywhere above never leaves a half-reversed line.
            for (int i = 0; i < ordered.Count; i++)
            {
                ordered[i].ReverseOwnDirection();
            }

            for (int i = ordered.Count - 1; i >= 1; i--)
            {
                ordered[i].SetNextReceiver(ordered[i - 1]);
            }

            ordered[0].SetNextReceiver(null);

            return true;
        }

        /// <summary>Live scene convenience — the only non-pure part, mirroring
        /// ConveyorConnectionFinder.FindAllInScene's split.</summary>
        public static bool TryReverseLine(string lineId, out string failureReason)
        {
            if (string.IsNullOrEmpty(lineId))
            {
                failureReason = "Geçersiz hat kimliği.";
                return false;
            }

            var lineSegments = new List<ConveyorSegment>();
            foreach (ConveyorSegment segment in Object.FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                if (segment.LineId == lineId)
                {
                    lineSegments.Add(segment);
                }
            }

            return TryReverseLine(lineSegments, ConveyorConnectionFinder.FindAllInScene(), out failureReason);
        }
    }
}
