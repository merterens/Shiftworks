using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>(Stage 13B) One tiled straight stretch of a computed route — either the
    /// route's only run (straight point-to-point) or one of the two runs either side of a
    /// single 90° corner. Tiling always divides the run's REAL length into ModuleCount equal
    /// pieces close to the module's nominal length (never a hardcoded exact multiple), so the
    /// player's two clicked points are matched exactly with no snapping discrepancy — the
    /// tradeoff, acceptable for this prototype stage, is that each tile's exact length can
    /// differ slightly route-to-route (its baked straight-prefab visual is stretched to fit,
    /// see ConveyorPlacementController).</summary>
    public readonly struct ConveyorRouteRun
    {
        public Vector3 Start { get; }
        public Vector3 End { get; }
        public int ModuleCount { get; }

        public ConveyorRouteRun(Vector3 start, Vector3 end, int moduleCount)
        {
            Start = start;
            End = end;
            ModuleCount = Mathf.Max(1, moduleCount);
        }

        public float Length => Vector3.Distance(Start, End);
        public Vector3 Direction => ModuleCount > 0 ? (End - Start).normalized : Vector3.forward;

        /// <summary>World position where tile index [0, ModuleCount) begins.</summary>
        public Vector3 TileStart(int index) => Vector3.Lerp(Start, End, index / (float)ModuleCount);

        /// <summary>World position where tile index [0, ModuleCount) ends — exactly equal to
        /// the next tile's TileStart, and the last tile's TileEnd is exactly End.</summary>
        public Vector3 TileEnd(int index) => Vector3.Lerp(Start, End, (index + 1) / (float)ModuleCount);
    }

    /// <summary>(Stage 13B) Outcome of a route calculation — either a fully valid, tiled
    /// route ready to preview/place, or an invalid one carrying a player-facing reason
    /// string (same "fail loud, once, with the exact reason" shape used across this
    /// project's other validation methods).</summary>
    public readonly struct ConveyorRouteResult
    {
        public bool IsValid { get; }
        public string InvalidReason { get; }
        public bool HasCorner { get; }
        public Vector3 CornerPoint { get; }
        public IReadOnlyList<ConveyorRouteRun> Runs { get; }
        public float TotalLength { get; }

        private ConveyorRouteResult(bool isValid, string invalidReason, bool hasCorner, Vector3 cornerPoint,
            IReadOnlyList<ConveyorRouteRun> runs, float totalLength)
        {
            IsValid = isValid;
            InvalidReason = invalidReason;
            HasCorner = hasCorner;
            CornerPoint = cornerPoint;
            Runs = runs;
            TotalLength = totalLength;
        }

        public static ConveyorRouteResult Invalid(string reason) =>
            new(false, reason, false, Vector3.zero, System.Array.Empty<ConveyorRouteRun>(), 0f);

        public static ConveyorRouteResult Valid(bool hasCorner, Vector3 cornerPoint, List<ConveyorRouteRun> runs)
        {
            float total = 0f;
            foreach (ConveyorRouteRun run in runs)
            {
                total += run.Length;
            }

            return new ConveyorRouteResult(true, "", hasCorner, cornerPoint, runs, total);
        }
    }

    /// <summary>(Stage 13B) Pure, deterministic route-building logic — no MonoBehaviour, no
    /// Physics, no scene dependency, so it is fully EditMode-testable on its own. Supports
    /// exactly the two shapes the approved design calls for at this stage: a straight run
    /// (start/end share X or share Z), or one 90°-corner L-route (start/end differ in both X
    /// and Z) — always routed "X first, then Z" so the same two points always produce the
    /// exact same route (never a random/shortest-path choice). Only same-height (horizontal)
    /// routes are supported, matching the approved design's "no inclines yet" scope.
    /// ConveyorPlacementController is the only intended caller; it supplies live floor/
    /// distance/overlap/balance checks on top of what this class can decide in isolation.</summary>
    public static class ConveyorRouteCalculator
    {
        public const float HeightTolerance = 0.05f;
        public const float AxisAlignedTolerance = 0.05f;
        public const float MinRouteLength = 0.5f;

        public static ConveyorRouteResult Calculate(Vector3 start, Vector3 end, float moduleLength, float maxRouteLength)
        {
            if (moduleLength <= 0f)
            {
                return ConveyorRouteResult.Invalid("Modül uzunluğu pozitif olmalı.");
            }

            if (Mathf.Abs(end.y - start.y) > HeightTolerance)
            {
                return ConveyorRouteResult.Invalid("Başlangıç ve bitiş noktası aynı yükseklikte olmalı (yatay konveyör).");
            }

            float dx = end.x - start.x;
            float dz = end.z - start.z;
            bool sameX = Mathf.Abs(dx) <= AxisAlignedTolerance;
            bool sameZ = Mathf.Abs(dz) <= AxisAlignedTolerance;

            List<ConveyorRouteRun> runs = new();
            bool hasCorner = false;
            Vector3 cornerPoint = Vector3.zero;

            if (sameX && sameZ)
            {
                // Degenerate (near-zero route) — let the MinRouteLength check below reject it
                // with one consistent message instead of a separate zero-length special case.
                runs.Add(BuildRun(start, end, moduleLength));
            }
            else if (sameZ)
            {
                runs.Add(BuildRun(start, end, moduleLength));
            }
            else if (sameX)
            {
                runs.Add(BuildRun(start, end, moduleLength));
            }
            else
            {
                hasCorner = true;
                cornerPoint = new Vector3(end.x, start.y, start.z);
                runs.Add(BuildRun(start, cornerPoint, moduleLength));
                runs.Add(BuildRun(cornerPoint, end, moduleLength));
            }

            ConveyorRouteResult candidate = ConveyorRouteResult.Valid(hasCorner, cornerPoint, runs);

            if (candidate.TotalLength < MinRouteLength)
            {
                return ConveyorRouteResult.Invalid($"Güzergâh çok kısa (en az {MinRouteLength:0.0}m olmalı).");
            }

            if (maxRouteLength > 0f && candidate.TotalLength > maxRouteLength)
            {
                return ConveyorRouteResult.Invalid($"Güzergâh çok uzun (en fazla {maxRouteLength:0.0}m olabilir).");
            }

            return candidate;
        }

        private static ConveyorRouteRun BuildRun(Vector3 start, Vector3 end, float moduleLength)
        {
            float length = Vector3.Distance(start, end);
            int moduleCount = Mathf.Max(1, Mathf.RoundToInt(length / moduleLength));
            return new ConveyorRouteRun(start, end, moduleCount);
        }
    }
}
