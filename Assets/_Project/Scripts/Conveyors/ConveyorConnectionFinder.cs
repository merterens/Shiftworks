using System.Collections.Generic;
using Shiftworks.Machines;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// (Stage 13C) The scene-wide connection registry IConveyorConnectable's own doc comment
    /// already flagged as "Stage 13C's job" — but deliberately NOT a stored, stateful
    /// registry: occupancy is always re-derived fresh from whatever every connectable's own
    /// GetConnectionPoints() reports right now, so there is nothing here that can ever drift
    /// out of sync with the real wiring (the same "single source of truth" principle every
    /// other system in this project already follows). The matching algorithm itself
    /// (TryFindSnapTarget) takes a plain connectable list rather than touching the scene, so
    /// it stays fully EditMode-testable with constructed test doubles — FindAllInScene is the
    /// only part that actually queries live GameObjects, kept separate on purpose.
    ///
    /// Direction convention this class relies on (see ConveyorConnectionPoint.Direction): every
    /// point's Direction is the outward-facing normal of that socket — for an Output, that is
    /// already the real direction product travels when leaving it; for an Input, it points
    /// AWAY from the receiver (the direction an upstream line should approach FROM), so the
    /// actual direction of travel arriving there is its negation. TryFindSnapTarget resolves
    /// this once here so no caller has to re-derive it.
    /// </summary>
    public static class ConveyorConnectionFinder
    {
        /// <summary>Finds the closest free, compatible connection point of the requested kind
        /// within snapDistance of point — "free" meaning: an Output is free when its own
        /// IsConnected is false (reliable today, see ConveyorConnectionPoint), an Input is free
        /// when no Output anywhere in the supplied list already has it as ConnectedTarget
        /// (Decision 1/2's "dolu bağlantı noktasına yeni bağlantı engellenir" / "bir bağlantı
        /// noktasına birden fazla hat bağlanamaz"). Returns false (match/travelDirection left
        /// default) if nothing qualifies within range — callers fall back to an unsnapped
        /// straight route exactly as if Stage 13C.2 didn't exist yet.</summary>
        public static bool TryFindSnapTarget(IEnumerable<IConveyorConnectable> connectables, Vector3 point,
            ConnectionPointKind wantedKind, float snapDistance, out ConveyorConnectionPoint match,
            out Vector3 travelDirection)
        {
            match = default;
            travelDirection = Vector3.zero;
            bool found = false;
            float bestDistanceSq = snapDistance * snapDistance;

            HashSet<Object> occupiedInputOwners = wantedKind == ConnectionPointKind.Input
                ? CollectOccupiedInputOwners(connectables)
                : null;

            foreach (IConveyorConnectable connectable in connectables)
            {
                if (connectable == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint candidate in connectable.GetConnectionPoints())
                {
                    if (candidate.Kind != wantedKind)
                    {
                        continue;
                    }

                    if (candidate.Kind == ConnectionPointKind.Output && candidate.IsConnected)
                    {
                        continue;
                    }

                    if (candidate.Kind == ConnectionPointKind.Input && occupiedInputOwners.Contains(candidate.Owner))
                    {
                        continue;
                    }

                    float distanceSq = (candidate.WorldPosition - point).sqrMagnitude;
                    if (distanceSq > bestDistanceSq)
                    {
                        continue;
                    }

                    bestDistanceSq = distanceSq;
                    match = candidate;
                    found = true;
                }
            }

            if (found)
            {
                travelDirection = match.Kind == ConnectionPointKind.Output ? match.Direction : -match.Direction;
            }

            return found;
        }

        /// <summary>(Stage 13C.10) Same matching/occupancy rules as TryFindSnapTarget above, but
        /// measures distance from the CAMERA RAY itself (clamped to [0, maxDistance] ahead of
        /// rayOrigin) to each candidate, instead of from a single floor-raycast hit point. This
        /// is what lets the player snap directly onto a connection point that sits well above
        /// any floor a straight-down-ish raycast could ever land on (e.g. a machine's Output,
        /// typically ~1.45m up) — the point just needs to be within snapDistance of where the
        /// player is LOOKING, at any height along that look, not of some floor point near it.
        /// Pure/stateless like its sibling (no Physics calls) — callers that care about line-
        /// of-sight occlusion (see ConveyorPlacementController) do that check themselves after
        /// this returns a candidate, since "is anything physically in the way" needs a live
        /// Physics.Raycast this class deliberately never performs (see class doc).</summary>
        public static bool TryFindSnapTargetAlongRay(IEnumerable<IConveyorConnectable> connectables,
            Vector3 rayOrigin, Vector3 rayDirection, float maxDistance, ConnectionPointKind wantedKind,
            float snapDistance, out ConveyorConnectionPoint match, out Vector3 travelDirection)
        {
            match = default;
            travelDirection = Vector3.zero;
            bool found = false;
            float bestDistanceSq = snapDistance * snapDistance;

            Vector3 direction = rayDirection.sqrMagnitude > 0.0001f ? rayDirection.normalized : Vector3.forward;

            HashSet<Object> occupiedInputOwners = wantedKind == ConnectionPointKind.Input
                ? CollectOccupiedInputOwners(connectables)
                : null;

            foreach (IConveyorConnectable connectable in connectables)
            {
                if (connectable == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint candidate in connectable.GetConnectionPoints())
                {
                    if (candidate.Kind != wantedKind)
                    {
                        continue;
                    }

                    if (candidate.Kind == ConnectionPointKind.Output && candidate.IsConnected)
                    {
                        continue;
                    }

                    if (candidate.Kind == ConnectionPointKind.Input && occupiedInputOwners.Contains(candidate.Owner))
                    {
                        continue;
                    }

                    Vector3 toCandidate = candidate.WorldPosition - rayOrigin;
                    float t = Vector3.Dot(toCandidate, direction);
                    if (t < 0f || t > maxDistance)
                    {
                        continue;
                    }

                    Vector3 closestOnRay = rayOrigin + direction * t;
                    float distanceSq = (candidate.WorldPosition - closestOnRay).sqrMagnitude;
                    if (distanceSq > bestDistanceSq)
                    {
                        continue;
                    }

                    bestDistanceSq = distanceSq;
                    match = candidate;
                    found = true;
                }
            }

            if (found)
            {
                travelDirection = match.Kind == ConnectionPointKind.Output ? match.Direction : -match.Direction;
            }

            return found;
        }

        /// <summary>(Decision 4, "sonsuz taşıma döngülerinin engellenmesi") Would wiring
        /// startOwner's output into endOwner's input close a loop? ConveyorSegment's own
        /// DetectCycle only walks the pure segment chain it was born into, once, at its own
        /// Start() — a brand-new snap connection rewires an EXISTING owner's output after that
        /// owner's Start() has already run, so that check alone cannot see a loop a new
        /// placement is about to create. This reuses the same ConnectedTarget data
        /// TryFindSnapTarget already relies on: after the hypothetical wiring, product would
        /// flow startOwner -> (new segments) -> endOwner -> (endOwner's own existing, unrelated
        /// output chain) -> ...; if that existing forward chain ever arrives back at startOwner,
        /// the new line would close a loop. Call this BEFORE wiring anything (the finder stays
        /// pure/stateless either way).</summary>
        public static bool WouldCreateCycle(IEnumerable<IConveyorConnectable> connectables, Object startOwner, Object endOwner)
        {
            if (startOwner == null || endOwner == null)
            {
                return false;
            }

            var forwardLink = new Dictionary<Object, Object>();
            foreach (IConveyorConnectable connectable in connectables)
            {
                if (connectable == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint point in connectable.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output && point.ConnectedTarget != null)
                    {
                        forwardLink[point.Owner] = point.ConnectedTarget;
                    }
                }
            }

            Object current = endOwner;
            int guard = 0;
            while (current != null && guard++ < 500)
            {
                if (ReferenceEquals(current, startOwner))
                {
                    return true;
                }

                forwardLink.TryGetValue(current, out current);
            }

            return false;
        }

        /// <summary>(Stage 13C post-closure fix) Scene-wide "does anything already feed this input
        /// owner" check, safe to call from INSIDE MachineController/OutputStorage's own
        /// GetConnectionPoints() — unlike looping every IConveyorConnectable generically
        /// (CollectOccupiedInputOwners/FindAllInScene), which would recurse forever the moment
        /// a machine/storage tried to compute its own Input.IsConnected that way (their
        /// GetConnectionPoints() would end up calling itself through the scan). Only
        /// ConveyorSegment and RawMaterialFeeder are scanned, deliberately: WireExistingOutputTo/
        /// BuildAndWireChain only ever wire an existing upstream's output into the FIRST newly
        /// placed segment, never directly into another machine/storage, so nothing else can
        /// legitimately feed a machine or storage input today — and neither scanned type's own
        /// GetConnectionPoints() ever calls back into this method, so there is no cycle.</summary>
        public static bool IsInputOccupied(Object inputOwner)
        {
            foreach (ConveyorSegment segment in Object.FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                foreach (ConveyorConnectionPoint point in segment.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output && ReferenceEquals(point.ConnectedTarget, inputOwner))
                    {
                        return true;
                    }
                }
            }

            foreach (RawMaterialFeeder feeder in Object.FindObjectsByType<RawMaterialFeeder>(FindObjectsSortMode.None))
            {
                foreach (ConveyorConnectionPoint point in feeder.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output && ReferenceEquals(point.ConnectedTarget, inputOwner))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static HashSet<Object> CollectOccupiedInputOwners(IEnumerable<IConveyorConnectable> connectables)
        {
            var occupied = new HashSet<Object>();
            foreach (IConveyorConnectable connectable in connectables)
            {
                if (connectable == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint point in connectable.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output && point.ConnectedTarget != null)
                    {
                        occupied.Add(point.ConnectedTarget);
                    }
                }
            }

            return occupied;
        }

        /// <summary>Live scene query — the only part of this class that isn't pure. Every
        /// concrete IConveyorConnectable type in the project today; adding a future one means
        /// adding one more line here, nothing else.</summary>
        public static List<IConveyorConnectable> FindAllInScene()
        {
            var result = new List<IConveyorConnectable>();

            foreach (ConveyorSegment segment in Object.FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                result.Add(segment);
            }

            foreach (MachineController machine in Object.FindObjectsByType<MachineController>(FindObjectsSortMode.None))
            {
                result.Add(machine);
            }

            foreach (RawMaterialFeeder feeder in Object.FindObjectsByType<RawMaterialFeeder>(FindObjectsSortMode.None))
            {
                result.Add(feeder);
            }

            foreach (OutputStorage storage in Object.FindObjectsByType<OutputStorage>(FindObjectsSortMode.None))
            {
                result.Add(storage);
            }

            return result;
        }
    }
}
