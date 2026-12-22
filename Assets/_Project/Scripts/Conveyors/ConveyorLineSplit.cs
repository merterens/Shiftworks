using System;
using System.Collections.Generic;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13D.1) After a single-segment removal leaves the REMAINING segments that used
    /// to share one LineId (ConveyorSegment's CURRENT physical-line identity — see that
    /// property's own doc) split into two or more physically disconnected pieces, each piece
    /// needs its own LineId again so ConveyorLineReversal's single-head/single-tail assumption
    /// keeps holding for every LineId going forward. OriginalBuildId (the construction-batch
    /// identity the player actually built/paid for as one group) is NEVER touched here — only
    /// LineId changes, via ConveyorSegment.AssignSplitLineId.
    ///
    /// Deliberately a separate, new static class rather than an addition to
    /// ConveyorLineReversal itself — that class's own job (validate+reverse one already-whole
    /// line) is untouched by this stage, exactly as the approved design requires. Walks
    /// connectivity the same way ConveyorLineReversal already does (each segment's own Output
    /// ConnectedTarget), so this is a second, pure/testable use of that same proven technique,
    /// not a new graph algorithm invented from scratch.
    /// </summary>
    public static class ConveyorLineSplit
    {
        /// <summary>Pure/testable core. `remainingSegments` must already exclude whatever was
        /// just removed — this never destroys or inspects anything beyond the given list, and
        /// never raises an exception for a list that turns out to still be one connected
        /// piece (the common case: removing either end of a line, not its middle) — it is
        /// simply a no-op then, since oldLineId already correctly describes every segment
        /// given.</summary>
        public static void ReassignLineIdsAfterRemoval(string oldLineId, IReadOnlyList<ConveyorSegment> remainingSegments)
        {
            if (string.IsNullOrEmpty(oldLineId) || remainingSegments == null || remainingSegments.Count == 0)
            {
                return;
            }

            List<List<ConveyorSegment>> components = FindConnectedComponents(remainingSegments);
            if (components.Count <= 1)
            {
                return;
            }

            // Deterministic regardless of scene/FindObjectsByType enumeration order: sort each
            // component's own members by InstanceId first, then order the components
            // themselves by (segment count desc, then lowest member InstanceId) — the same
            // "never rely on unordered-collection iteration order" discipline
            // ConveyorCostApportionment's tie-break already follows.
            foreach (List<ConveyorSegment> component in components)
            {
                component.Sort((a, b) => string.CompareOrdinal(a.InstanceId, b.InstanceId));
            }

            components.Sort((a, b) =>
            {
                if (a.Count != b.Count)
                {
                    return b.Count - a.Count;
                }

                return string.CompareOrdinal(a[0].InstanceId, b[0].InstanceId);
            });

            // Largest remaining piece keeps the old LineId (a no-op write, kept explicit for
            // clarity/robustness rather than relying on the field already holding it) — every
            // other piece gets a brand-new one.
            foreach (ConveyorSegment segment in components[0])
            {
                segment.AssignSplitLineId(oldLineId);
            }

            for (int i = 1; i < components.Count; i++)
            {
                string newLineId = Guid.NewGuid().ToString("N");
                foreach (ConveyorSegment segment in components[i])
                {
                    segment.AssignSplitLineId(newLineId);
                }
            }
        }

        private static List<List<ConveyorSegment>> FindConnectedComponents(IReadOnlyList<ConveyorSegment> segments)
        {
            var segmentSet = new HashSet<ConveyorSegment>(segments);
            var adjacency = new Dictionary<ConveyorSegment, List<ConveyorSegment>>();
            foreach (ConveyorSegment segment in segments)
            {
                adjacency[segment] = new List<ConveyorSegment>();
            }

            foreach (ConveyorSegment segment in segments)
            {
                foreach (ConveyorConnectionPoint point in segment.GetConnectionPoints())
                {
                    if (point.Kind != ConnectionPointKind.Output)
                    {
                        continue;
                    }

                    if (point.ConnectedTarget is ConveyorSegment target && segmentSet.Contains(target))
                    {
                        adjacency[segment].Add(target);
                        adjacency[target].Add(segment);
                    }
                }
            }

            var visited = new HashSet<ConveyorSegment>();
            var components = new List<List<ConveyorSegment>>();

            foreach (ConveyorSegment segment in segments)
            {
                if (visited.Contains(segment))
                {
                    continue;
                }

                var component = new List<ConveyorSegment>();
                var queue = new Queue<ConveyorSegment>();
                queue.Enqueue(segment);
                visited.Add(segment);

                while (queue.Count > 0)
                {
                    ConveyorSegment current = queue.Dequeue();
                    component.Add(current);

                    foreach (ConveyorSegment neighbor in adjacency[current])
                    {
                        if (visited.Add(neighbor))
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                components.Add(component);
            }

            return components;
        }
    }
}
