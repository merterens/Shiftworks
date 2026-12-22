using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>(Stage 13C) One straight tile along a (possibly curved) computed route — the
    /// curved-route equivalent of ConveyorRouteRun, but already fully resolved to a single
    /// (Start, End) pair rather than a run+ModuleCount, because a curve has no single uniform
    /// Direction to tile against. Every consumer (placement preview, ConfirmPlacement) only
    /// ever needs exactly this: enough (Start, End) pairs to Instantiate a chain of real,
    /// unmodified ConveyorSegment instances — see ConveyorCurveCalculator's class doc for why
    /// no new movement/physics code was written for curves at all.</summary>
    public readonly struct ConveyorCurveTile
    {
        public Vector3 Start { get; }
        public Vector3 End { get; }

        /// <summary>(Stage 13C.7) Extra points along the REAL Bezier curve strictly between
        /// Start and End (both already included as the first/last entries) — purely
        /// additional data for the new seamless belt mesh (ConveyorBeltMeshBuilder) to
        /// consume; every pre-existing caller (placement preview boxes, overlap checks,
        /// PlaceModule's straight-chord instantiation) still only ever reads Start/End/
        /// Length/Direction exactly as before, so this is a pure addition, not a behavior
        /// change. Null/empty for a tile built via the 2-argument constructor (e.g. any
        /// EditMode test that constructs a tile directly) — callers that want curvature
        /// detail must tolerate that and fall back to the straight Start/End chord.</summary>
        public IReadOnlyList<Vector3> CenterlineSamples { get; }

        /// <summary>(Stage 13C.7) The REAL Bezier tangent (flattened horizontal, normalized),
        /// one per CenterlineSamples entry — lets ConveyorBeltMeshBuilder orient each cross-
        /// section from the curve's own exact mathematical tangent instead of a finite-
        /// difference estimate. This is what makes two adjacent tiles' shared boundary ring
        /// come out IDENTICAL (not merely close): both tiles' boundary sample is the same
        /// arc-length point, evaluated through the same EvaluateBezierVelocity function — the
        /// same input always gives the same output, so there is no left-tile-vs-right-tile
        /// estimation mismatch to show up as a seam. Null/empty alongside CenterlineSamples
        /// for a 2-argument-constructed tile.</summary>
        public IReadOnlyList<Vector3> CenterlineTangents { get; }

        public ConveyorCurveTile(Vector3 start, Vector3 end)
        {
            Start = start;
            End = end;
            CenterlineSamples = null;
            CenterlineTangents = null;
        }

        public ConveyorCurveTile(Vector3 start, Vector3 end, IReadOnlyList<Vector3> centerlineSamples,
            IReadOnlyList<Vector3> centerlineTangents)
        {
            Start = start;
            End = end;
            CenterlineSamples = centerlineSamples;
            CenterlineTangents = centerlineTangents;
        }

        public float Length => Vector3.Distance(Start, End);
        public Vector3 Direction => Length > 0.0001f ? (End - Start).normalized : Vector3.forward;
    }

    /// <summary>(Stage 13C) Outcome of ConveyorCurveCalculator.Calculate — same "fail loud,
    /// once, with the exact reason" shape as ConveyorRouteResult.</summary>
    public readonly struct ConveyorCurveRouteResult
    {
        public bool IsValid { get; }
        public string InvalidReason { get; }
        public float TotalLength { get; }
        public IReadOnlyList<ConveyorCurveTile> Tiles { get; }

        private ConveyorCurveRouteResult(bool isValid, string invalidReason, float totalLength,
            IReadOnlyList<ConveyorCurveTile> tiles)
        {
            IsValid = isValid;
            InvalidReason = invalidReason;
            TotalLength = totalLength;
            Tiles = tiles;
        }

        public static ConveyorCurveRouteResult Invalid(string reason) =>
            new(false, reason, 0f, System.Array.Empty<ConveyorCurveTile>());

        public static ConveyorCurveRouteResult Valid(float totalLength, List<ConveyorCurveTile> tiles) =>
            new(true, "", totalLength, tiles);
    }

    /// <summary>
    /// (Stage 13C) Pure, deterministic, EditMode-testable free-angle route builder — the
    /// generalization "Mevcut X-Z rota hesaplama sistemini geliştir" asked for, added
    /// alongside ConveyorRouteCalculator rather than inside it, so every one of that class's
    /// existing (axis-aligned, 90°-corner) tests and callers keep working completely
    /// unmodified.
    ///
    /// Curve choice: a cubic Bezier built from each endpoint's position + required tangent
    /// (the direction a connected machine/storage/segment forces the belt to enter/exit at —
    /// see IConveyorConnectable). A cubic Bezier is the right tool here for one concrete
    /// reason: it is G1-continuous by construction (the curve's tangent at t=0 is exactly the
    /// supplied start tangent, and at t=1 exactly the end tangent), so a route that must line
    /// up with two independently-facing connection points always joins both cleanly with no
    /// extra smoothing step. When a tangent is left null (an unconnected, freely-placed end),
    /// it defaults to the straight chord direction — and when BOTH ends default that way, the
    /// four control points end up exactly collinear, so the "curve" is geometrically a straight
    /// line: the new free-angle path and the old straight/point-to-point behavior are the same
    /// mathematical family, not two different code paths that could drift apart.
    ///
    /// Movement architecture (the actual reason this stayed low-risk): nothing about how an
    /// item MOVES was touched. ConveyorSegment.Update() still does a plain Vector3.Lerp between
    /// its own startPoint/endPoint, completely unaware a curve was ever involved — this class
    /// only decides WHERE those per-tile start/end points sit, by sampling the Bezier into an
    /// arc-length table (built once here, never per-frame) and cutting it into N tiles of near-
    /// equal REAL length (same tiling principle ConveyorRouteCalculator.BuildRun already uses
    /// for straight runs). Chaining N short straight segments along a smooth curve is visually
    /// indistinguishable from a continuously-curving belt once tiles are close to the module's
    /// nominal length, and it means every already-proven piece of ConveyorSegment (hand-off,
    /// power gating, single-occupancy, back-pressure, auto-detect) keeps working on a curved
    /// line with zero new code and zero new failure modes.
    ///
    /// (Stage 13C.8) Manual curvature: an unsnapped end's tangent no longer ALWAYS defaults to
    /// the straight chord — it defaults to the chord rotated by `manualCurvatureDegrees` around
    /// world-up (opposite sign at each end, so both ends bulge the SAME direction instead of
    /// producing an S-curve — see the matching comment at the call site for the circular-arc
    /// reasoning). A snapped end's forced tangent is completely unaffected either way, since
    /// ResolveTangent only ever consults the fallback when there is no forced tangent. This is
    /// still the exact same single cubic Bezier, not a second route system: manual curvature is
    /// just a different choice of fallback tangent, nothing about tiling/validation/mesh-sampling
    /// changed.
    /// </summary>
    public static class ConveyorCurveCalculator
    {
        /// <summary>How far each control point sits from its endpoint, as a fraction of the
        /// straight-line chord length. 1/3 is the standard "visually natural" cubic default
        /// (keeps the curve from bulging past the chord's bounding box for any tangent up to
        /// 90° off the chord) — not a value the user has finalized, chosen for this reason and
        /// reported as such.</summary>
        public const float ControlRatio = 1f / 3f;

        /// <summary>(Stage 13C.7) How many points ConveyorBeltMeshBuilder gets per tile along
        /// the real curve (including both endpoints) — 6 keeps even the sharpest allowed
        /// turn (minTurnRadius) visually smooth within a single ~2m module while staying a
        /// tiny, one-time, per-placement cost (never per-frame). Not performance-critical at
        /// this prototype's scale (see Stage 13C.7 report's measured counts).</summary>
        private const int CrossSectionsPerTile = 6;

        /// <summary>Fixed sample resolution for the one-time arc-length table. 48 segments is
        /// far more than this prototype's route lengths (≤ a few tens of metres) need for
        /// sub-centimetre arc-length accuracy, while staying a small, constant, one-time cost
        /// (never per-frame, never per-item) — see class doc.</summary>
        private const int ArcSampleCount = 48;

        /// <summary>Rounds a length to the nearest millimetre before any validity/cost
        /// decision is made from it — the single-rounding-point fix for the known ±$1 cost
        /// discrepancy (two summed Vector3.Distance calls can land a hair above a "clean"
        /// value like 5.0, which a naive CeilToInt then rounds up a whole unit too far).</summary>
        public static float RoundLength(float length) => Mathf.Round(length * 1000f) / 1000f;

        /// <summary>(Stage 13C.10) Bounds how much a route may rise/fall per metre of HORIZONTAL
        /// run — NOT a new incline/slope mechanic (no grade control, no per-tile tuning, no new
        /// UI): this is the only number this stage adds, and it widens the single existing gate
        /// below from a flat 0.05m wall to a gate that scales with distance. 0.5 (~26.6°) was
        /// picked because it comfortably covers the real height gaps this project's own machine
        /// connection points already have (CuttingMachine Output 1.45m -> OutputStorage Input
        /// 0.50m, a 0.95m drop over a 3.6m horizontal run = ratio ~0.26, roughly half this bound)
        /// while still rejecting a near-vertical "conveyor" (e.g. a 1m rise over a 0.5m horizontal
        /// run), which nothing in this project asks for or needs. Every already-3D Bezier/tiling/
        /// mesh calculation below is completely unchanged — once start.y and end.y are allowed to
        /// differ, the existing cubic Bezier (see class doc: p1.y==p0.y, p2.y==p3.y because the
        /// fallback/forced tangents are always flattened to horizontal) already interpolates
        /// height smoothly between them with zero new code.</summary>
        public const float MaxHeightPerHorizontalMetre = 0.5f;

        public static ConveyorCurveRouteResult Calculate(Vector3 start, Vector3? startTangent, Vector3 end,
            Vector3? endTangent, float moduleLength, float maxRouteLength, float minTurnRadius,
            float manualCurvatureDegrees = 0f)
        {
            if (moduleLength <= 0f)
            {
                return ConveyorCurveRouteResult.Invalid("Modül uzunluğu pozitif olmalı.");
            }

            float heightDiff = Mathf.Abs(end.y - start.y);
            float horizontalDistance = new Vector2(end.x - start.x, end.z - start.z).magnitude;
            float maxHeightDiff = Mathf.Max(ConveyorRouteCalculator.HeightTolerance,
                horizontalDistance * MaxHeightPerHorizontalMetre);
            if (heightDiff > maxHeightDiff)
            {
                return ConveyorCurveRouteResult.Invalid(
                    $"Yükseklik farkı çok büyük (en fazla {maxHeightDiff:0.00}m olabilir, gerçek: {heightDiff:0.00}m).");
            }

            Vector3 chord = end - start;
            float chordLength = chord.magnitude;
            Vector3 chordDirection = chordLength > 0.0001f ? chord / chordLength : Vector3.forward;

            // (Stage 13C.8) Manual curvature only ever supplies the FALLBACK direction
            // ResolveTangent uses when that end has no forced (snapped) tangent — a snapped
            // end's forced direction is returned completely unchanged by ResolveTangent
            // regardless of this value, so "zorunlu teğetlerin korunması" holds structurally,
            // not by a separate check. Rotating the two fallbacks by OPPOSITE signs (+θ at the
            // start, -θ at the end) is what produces a single, smooth, one-directional bulge
            // instead of an S-curve — see the class doc's "manual curvature" note for the
            // circular-arc derivation (a semicircle's entry/exit tangents are mirror images of
            // the chord, not identical rotations of it). manualCurvatureDegrees=0 makes both
            // rotations a no-op, so every pre-13C.8 caller (including every existing EditMode
            // test and the alternative-route legs, which intentionally never pass this
            // parameter) reproduces the exact previous straight-chord-fallback behavior.
            Vector3 t0 = ResolveTangent(startTangent, RotateAroundY(chordDirection, manualCurvatureDegrees));
            Vector3 t1 = ResolveTangent(endTangent, RotateAroundY(chordDirection, -manualCurvatureDegrees));

            float controlDistance = chordLength * ControlRatio;
            Vector3 p0 = start;
            Vector3 p1 = start + t0 * controlDistance;
            Vector3 p2 = end - t1 * controlDistance;
            Vector3 p3 = end;

            BuildArcLengthTable(p0, p1, p2, p3, out float[] cumulativeLengths, out float[] tValues,
                out float maxCurvature);

            float totalLength = RoundLength(cumulativeLengths[ArcSampleCount]);

            if (totalLength < ConveyorRouteCalculator.MinRouteLength)
            {
                return ConveyorCurveRouteResult.Invalid(
                    $"Güzergâh çok kısa (en az {ConveyorRouteCalculator.MinRouteLength:0.0}m olmalı).");
            }

            if (maxRouteLength > 0f && totalLength > maxRouteLength)
            {
                return ConveyorCurveRouteResult.Invalid($"Güzergâh çok uzun (en fazla {maxRouteLength:0.0}m olabilir).");
            }

            if (minTurnRadius > 0f && maxCurvature > 1f / minTurnRadius + 0.0001f)
            {
                return ConveyorCurveRouteResult.Invalid(
                    $"Güvensiz dönüş yarıçapı (minimum {minTurnRadius:0.0}m olmalı, gerçek: {1f / Mathf.Max(0.0001f, maxCurvature):0.0}m).");
            }

            int tileCount = Mathf.Max(1, Mathf.RoundToInt(totalLength / moduleLength));
            List<ConveyorCurveTile> tiles = new(tileCount);

            for (int i = 0; i < tileCount; i++)
            {
                float distStart = totalLength * i / tileCount;
                float distEnd = totalLength * (i + 1) / tileCount;

                Vector3 tileStart = i == 0 ? start : EvaluateBezier(p0, p1, p2, p3,
                    SampleTForDistance(distStart, cumulativeLengths, tValues));
                Vector3 tileEnd = i == tileCount - 1 ? end : EvaluateBezier(p0, p1, p2, p3,
                    SampleTForDistance(distEnd, cumulativeLengths, tValues));

                Vector3[] samples = new Vector3[CrossSectionsPerTile];
                Vector3[] tangents = new Vector3[CrossSectionsPerTile];
                for (int s = 0; s < CrossSectionsPerTile; s++)
                {
                    float distSample = Mathf.Lerp(distStart, distEnd, s / (float)(CrossSectionsPerTile - 1));
                    float sampleT = SampleTForDistance(distSample, cumulativeLengths, tValues);
                    samples[s] = s == 0 ? tileStart : s == CrossSectionsPerTile - 1 ? tileEnd
                        : EvaluateBezier(p0, p1, p2, p3, sampleT);
                    tangents[s] = ResolveTangent(EvaluateBezierVelocity(p0, p1, p2, p3, sampleT), chordDirection);
                }

                tiles.Add(new ConveyorCurveTile(tileStart, tileEnd, samples, tangents));
            }

            return ConveyorCurveRouteResult.Valid(totalLength, tiles);
        }

        private static Vector3 ResolveTangent(Vector3? tangent, Vector3 fallback)
        {
            if (tangent == null)
            {
                return fallback;
            }

            Vector3 flat = new(tangent.Value.x, 0f, tangent.Value.z);
            return flat.sqrMagnitude > 0.0001f ? flat.normalized : fallback;
        }

        /// <summary>(Stage 13C.8) Rotates a direction around the world-up axis by the given
        /// angle — the sole building block manual curvature needs. Rotating around world-up
        /// only ever changes a vector's horizontal (XZ) component, so this stays correct even
        /// for chordDirection on a sloped route (Stage 13C.10) — the vertical component (if
        /// any) passes through untouched.</summary>
        private static Vector3 RotateAroundY(Vector3 direction, float degrees)
        {
            return Mathf.Abs(degrees) < 0.0001f ? direction : Quaternion.AngleAxis(degrees, Vector3.up) * direction;
        }

        private static Vector3 EvaluateBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return (u * u * u) * p0 + 3f * (u * u) * t * p1 + 3f * u * (t * t) * p2 + (t * t * t) * p3;
        }

        private static Vector3 EvaluateBezierVelocity(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return 3f * (u * u) * (p1 - p0) + 6f * u * t * (p2 - p1) + 3f * (t * t) * (p3 - p2);
        }

        private static Vector3 EvaluateBezierAcceleration(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return 6f * u * (p2 - 2f * p1 + p0) + 6f * t * (p3 - 2f * p2 + p1);
        }

        /// <summary>Samples the curve at ArcSampleCount+1 evenly-t-spaced points once, building
        /// a cumulative-arc-length lookup table alongside the matching t values — the only
        /// per-placement (never per-frame) cost this whole feature pays. Also tracks the
        /// largest curvature seen along the curve (κ = |B'×B''| / |B'|³, the standard planar
        /// curvature formula — cross product of two horizontal-plane vectors is purely
        /// vertical, so its magnitude is exactly the 2D cross product) for the minimum-turn-
        /// radius safety check.</summary>
        private static void BuildArcLengthTable(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3,
            out float[] cumulativeLengths, out float[] tValues, out float maxCurvature)
        {
            cumulativeLengths = new float[ArcSampleCount + 1];
            tValues = new float[ArcSampleCount + 1];
            maxCurvature = 0f;

            Vector3 previous = p0;
            cumulativeLengths[0] = 0f;
            tValues[0] = 0f;

            for (int i = 1; i <= ArcSampleCount; i++)
            {
                float t = i / (float)ArcSampleCount;
                Vector3 point = EvaluateBezier(p0, p1, p2, p3, t);
                cumulativeLengths[i] = cumulativeLengths[i - 1] + Vector3.Distance(previous, point);
                tValues[i] = t;
                previous = point;

                Vector3 velocity = EvaluateBezierVelocity(p0, p1, p2, p3, t);
                float speed = velocity.magnitude;
                if (speed > 0.0001f)
                {
                    Vector3 acceleration = EvaluateBezierAcceleration(p0, p1, p2, p3, t);
                    float cross = velocity.x * acceleration.z - velocity.z * acceleration.x;
                    float curvature = Mathf.Abs(cross) / (speed * speed * speed);
                    maxCurvature = Mathf.Max(maxCurvature, curvature);
                }
            }
        }

        /// <summary>Inverse lookup: given a target arc-length distance, finds the matching
        /// Bezier t via linear interpolation between the two bracketing table entries — O(n)
        /// over a fixed, tiny (ArcSampleCount) table, called a handful of times per placement
        /// (never per-frame), so no binary search or caching is needed here.</summary>
        private static float SampleTForDistance(float targetDistance, float[] cumulativeLengths, float[] tValues)
        {
            if (targetDistance <= 0f)
            {
                return 0f;
            }

            float total = cumulativeLengths[ArcSampleCount];
            if (targetDistance >= total)
            {
                return 1f;
            }

            for (int i = 1; i <= ArcSampleCount; i++)
            {
                if (cumulativeLengths[i] >= targetDistance)
                {
                    float segmentLength = cumulativeLengths[i] - cumulativeLengths[i - 1];
                    float localT = segmentLength > 0.0001f
                        ? (targetDistance - cumulativeLengths[i - 1]) / segmentLength
                        : 0f;
                    return Mathf.Lerp(tValues[i - 1], tValues[i], localT);
                }
            }

            return 1f;
        }
    }
}
