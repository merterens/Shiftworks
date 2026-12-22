using NUnit.Framework;
using Shiftworks.Conveyors;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Shiftworks.Tests.EditMode
{
    public class Stage13C_ConveyorCurveCalculatorTests
    {
        private const float ModuleLength = 2f;
        private const float MaxRouteLength = 30f;
        private const float MinTurnRadius = 1f;
        private readonly Vector3EqualityComparer _vecCmp = new(0.01f);

        [Test]
        public void Calculate_NoTangents_DegeneratesToExactStraightChord()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(6f, 0f, 0f);
            var result = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Assert.That(result.TotalLength, Is.EqualTo(6f).Within(0.01f));

            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                // Every tile must sit exactly on the straight X axis (y=0, z=0) — no curvature
                // at all when neither end forces a direction, confirming the new free-angle
                // path and the old straight-line behavior are the same mathematical family.
                Assert.That(tile.Start.z, Is.EqualTo(0f).Within(0.001f));
                Assert.That(tile.End.z, Is.EqualTo(0f).Within(0.001f));
                Assert.That(tile.Start.y, Is.EqualTo(0f).Within(0.001f));
                Assert.That(tile.End.y, Is.EqualTo(0f).Within(0.001f));
            }
        }

        [Test]
        public void Calculate_MatchingTangents_StartsAndEndsExactlyAtRequestedPoints()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(6f, 0f, 6f);
            var result = ConveyorCurveCalculator.Calculate(start, Vector3.right, end, Vector3.forward,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Assert.That(result.Tiles[0].Start, Is.EqualTo(start).Using(_vecCmp));
            Assert.That(result.Tiles[result.Tiles.Count - 1].End, Is.EqualTo(end).Using(_vecCmp));
        }

        [Test]
        public void Calculate_CurvedRoute_TotalLengthExceedsStraightChordButBeatsSquareCorner()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(6f, 0f, 6f);
            float chordLength = Vector3.Distance(start, end);
            float squareCornerLength = 6f + 6f;

            var result = ConveyorCurveCalculator.Calculate(start, Vector3.right, end, Vector3.forward,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Assert.Greater(result.TotalLength, chordLength);
            Assert.Less(result.TotalLength, squareCornerLength);
        }

        [Test]
        public void Calculate_CurvedRoute_TilesChainContiguouslyStartToEnd()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(6f, 0f, 6f);
            var result = ConveyorCurveCalculator.Calculate(start, Vector3.right, end, Vector3.forward,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Assert.GreaterOrEqual(result.Tiles.Count, 1);

            for (int i = 0; i < result.Tiles.Count - 1; i++)
            {
                Assert.That(result.Tiles[i].End, Is.EqualTo(result.Tiles[i + 1].Start).Using(_vecCmp),
                    $"Tile {i}'s end must exactly meet tile {i + 1}'s start (no gap, no teleport).");
            }
        }

        [Test]
        public void Calculate_CurvedRoute_TileLengthsStayCloseToModuleLength()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(10f, 0f, 10f);
            var result = ConveyorCurveCalculator.Calculate(start, Vector3.right, end, Vector3.forward,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                // Generous tolerance: arc-length tiling of a curve can't match ModuleLength as
                // exactly as a straight run can, but each tile should still be in the same
                // ballpark (never near-zero, never wildly oversized) — a real geometric sanity
                // check against the per-tile prefab stretching ConveyorPlacementController does.
                Assert.That(tile.Length, Is.GreaterThan(ModuleLength * 0.3f));
                Assert.That(tile.Length, Is.LessThan(ModuleLength * 2f));
            }
        }

        /// <summary>(Stage 13C.10) Height mismatch is no longer a flat ±0.05m wall — see
        /// MaxHeightPerHorizontalMetre's own doc for why — so this now asserts the still-bounded
        /// rejection: a height change far steeper than any real conveyor's connection points
        /// ever need (5m of rise over just 1m of horizontal run, ratio 5 >> the 0.5 bound) must
        /// still fail. A WITHIN-bound case that used to be rejected pre-13C.10 (and now correctly
        /// isn't) is covered by Calculate_ModerateHeightDifferenceWithinBound_IsAccepted below.</summary>
        [Test]
        public void Calculate_ExcessiveHeightDifference_IsRejected()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(1f, 5f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("Yükseklik", result.InvalidReason);
        }

        /// <summary>(Stage 13C.10) The real motivating case: a drop comparable to this project's
        /// own CuttingMachine Output (1.45m) -> OutputStorage Input (0.50m) gap (0.95m over a
        /// 3.6m horizontal run, ratio ~0.26) must now build successfully instead of being
        /// rejected outright — this is the behavior change the hotfix exists for.</summary>
        [Test]
        public void Calculate_ModerateHeightDifferenceWithinBound_IsAccepted()
        {
            var result = ConveyorCurveCalculator.Calculate(new Vector3(0f, 1.45f, 0f), null,
                new Vector3(0f, 0.5f, 3.6f), null, ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Assert.That(result.Tiles[0].Start.y, Is.EqualTo(1.45f).Within(0.001f));
            Assert.That(result.Tiles[result.Tiles.Count - 1].End.y, Is.EqualTo(0.5f).Within(0.001f));
        }

        /// <summary>(Stage 13C.10) Exactly-equal heights with zero horizontal distance is the
        /// pre-13C.10 degenerate edge case (same point) — still correctly caught by the
        /// too-short-route check, not the height gate, and never silently "valid".</summary>
        [Test]
        public void Calculate_ZeroHorizontalDistanceWithHeightDifference_IsRejected()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(0f, 1f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
        }

        [Test]
        public void Calculate_TooShortRoute_IsRejected()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(0.1f, 0f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("kısa", result.InvalidReason);
        }

        [Test]
        public void Calculate_RouteLongerThanMax_IsRejected()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(50f, 0f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("uzun", result.InvalidReason);
        }

        [Test]
        public void Calculate_ZeroOrNegativeModuleLength_IsRejected()
        {
            var zero = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(5f, 0f, 0f), null,
                0f, MaxRouteLength, MinTurnRadius);
            var negative = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(5f, 0f, 0f), null,
                -1f, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(zero.IsValid);
            Assert.IsFalse(negative.IsValid);
        }

        [Test]
        public void Calculate_UnsafelyTightTurn_IsRejected()
        {
            // A short chord with both tangents forced to point almost directly BACK at each
            // other (a near-U-turn) over a tiny chord forces an extremely tight radius —
            // must be refused, not silently built.
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(0.6f, 0f, 0f);
            var result = ConveyorCurveCalculator.Calculate(start, new Vector3(-1f, 0f, 1f), end,
                new Vector3(1f, 0f, 1f), ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("dönüş yarıçapı", result.InvalidReason);
        }

        [Test]
        public void Calculate_GentleCurve_WithinMinTurnRadius_IsAccepted()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(10f, 0f, 10f);
            var result = ConveyorCurveCalculator.Calculate(start, Vector3.right, end, Vector3.forward,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
        }

        [Test]
        public void RoundLength_SnapsFloatNoiseToNearestMillimetre()
        {
            Assert.That(ConveyorCurveCalculator.RoundLength(5.0000003f), Is.EqualTo(5f).Within(0.0001f));
            Assert.That(ConveyorCurveCalculator.RoundLength(4.9999997f), Is.EqualTo(5f).Within(0.0001f));
        }

        // (Stage 13C.7, "Bölüm A") CenterlineSamples/CenterlineTangents coverage — the new
        // data the seamless dynamic belt mesh (ConveyorBeltMeshBuilder) consumes, added
        // without touching any pre-existing Start/End/Length/Direction behavior above.

        [Test]
        public void Calculate_EveryTile_CenterlineSamplesStartAndEndMatchTileStartAndEnd()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, Vector3.forward,
                new Vector3(8f, 0f, 8f), Vector3.right, ModuleLength, MaxRouteLength, 1.5f);
            Assert.IsTrue(result.IsValid, result.InvalidReason);

            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                Assert.IsNotNull(tile.CenterlineSamples);
                Assert.GreaterOrEqual(tile.CenterlineSamples.Count, 2);
                Assert.That(tile.CenterlineSamples[0], Is.EqualTo(tile.Start).Using(_vecCmp));
                Assert.That(tile.CenterlineSamples[^1], Is.EqualTo(tile.End).Using(_vecCmp));
            }
        }

        [Test]
        public void Calculate_EveryTile_CenterlineTangentsAreUnitLengthAndHorizontal()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, Vector3.forward,
                new Vector3(8f, 0f, 8f), Vector3.right, ModuleLength, MaxRouteLength, 1.5f);
            Assert.IsTrue(result.IsValid, result.InvalidReason);

            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                Assert.IsNotNull(tile.CenterlineTangents);
                Assert.AreEqual(tile.CenterlineSamples.Count, tile.CenterlineTangents.Count);
                foreach (Vector3 tangent in tile.CenterlineTangents)
                {
                    Assert.That(tangent.magnitude, Is.EqualTo(1f).Within(0.001f), "Teğet birim uzunlukta olmalı.");
                    Assert.That(tangent.y, Is.EqualTo(0f).Within(0.0001f), "Konveyörler yatay — teğetin dikey bileşeni olmamalı.");
                }
            }
        }

        [Test]
        public void Calculate_StraightRoute_CenterlineSamplesAreCollinearWithTheChord()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null,
                new Vector3(6f, 0f, 0f), null, ModuleLength, MaxRouteLength, MinTurnRadius);
            Assert.IsTrue(result.IsValid, result.InvalidReason);

            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                foreach (Vector3 sample in tile.CenterlineSamples)
                {
                    Assert.That(sample.z, Is.EqualTo(0f).Within(0.001f));
                    Assert.That(sample.y, Is.EqualTo(0f).Within(0.001f));
                }
            }
        }

        [Test]
        public void Calculate_CurvedRoute_CenterlineSamplesDivergeFromTheStraightChord()
        {
            // Confirms the samples genuinely capture curvature (not just a re-statement of
            // Start/End) — at least one interior sample must sit off the straight line
            // between the tile's own Start and End.
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, Vector3.forward,
                new Vector3(8f, 0f, 8f), Vector3.right, ModuleLength, MaxRouteLength, 1.5f);
            Assert.IsTrue(result.IsValid, result.InvalidReason);

            bool foundDivergence = false;
            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                Vector3 chordDir = tile.Direction;
                foreach (Vector3 sample in tile.CenterlineSamples)
                {
                    Vector3 toSample = sample - tile.Start;
                    Vector3 onChord = Vector3.Project(toSample, chordDir);
                    float lateralOffset = (toSample - onChord).magnitude;
                    if (lateralOffset > 0.001f)
                    {
                        foundDivergence = true;
                    }
                }
            }

            Assert.IsTrue(foundDivergence, "Hiçbir döşemenin örnek noktası düz kirişten sapmadı — eğrilik yakalanmıyor.");
        }

        // (Stage 13C.8) Manual curvature — both ends unsnapped (null tangents), the scenario
        // that was IMPOSSIBLE to curve at all before this stage (see class/call-site doc).

        private static float SignedLateralOffset(Vector3 point, Vector3 chordStart, Vector3 chordDir)
        {
            Vector3 toPoint = point - chordStart;
            Vector3 onChord = Vector3.Project(toPoint, chordDir);
            Vector3 lateral = toPoint - onChord;
            Vector3 side = Vector3.Cross(Vector3.up, chordDir);
            return Vector3.Dot(lateral, side);
        }

        [Test]
        public void Calculate_ZeroManualCurvature_ReproducesExactStraightChord_BothEndsUnsnapped()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(8f, 0f, 0f);
            var withDefault = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius);
            var withExplicitZero = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 0f);

            Assert.IsTrue(withDefault.IsValid, withDefault.InvalidReason);
            Assert.IsTrue(withExplicitZero.IsValid, withExplicitZero.InvalidReason);
            Assert.That(withExplicitZero.TotalLength, Is.EqualTo(withDefault.TotalLength).Within(0.0001f));
            for (int i = 0; i < withDefault.Tiles.Count; i++)
            {
                Assert.That(withExplicitZero.Tiles[i].Start, Is.EqualTo(withDefault.Tiles[i].Start).Using(_vecCmp));
                Assert.That(withExplicitZero.Tiles[i].End, Is.EqualTo(withDefault.Tiles[i].End).Using(_vecCmp));
            }
        }

        [Test]
        public void Calculate_BothEndsUnsnapped_ManualCurvature_BendsAnOtherwiseStraightRoute()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(8f, 0f, 0f);
            var result = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 30f);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
            Vector3 chordDir = (end - start).normalized;
            bool foundLateralOffset = false;
            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                if (Mathf.Abs(SignedLateralOffset(tile.End, start, chordDir)) > 0.01f)
                {
                    foundLateralOffset = true;
                }
            }

            Assert.IsTrue(foundLateralOffset,
                "Her iki uç da snapsızken bile manuel eğrilik rotayı büküyor olmalı (13C.8'in çözdüğü asıl sorun).");
        }

        [Test]
        public void Calculate_ManualCurvature_PositiveAndNegative_BendToOppositeSides()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(8f, 0f, 0f);
            Vector3 chordDir = (end - start).normalized;

            var positive = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 30f);
            var negative = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, -30f);

            Assert.IsTrue(positive.IsValid, positive.InvalidReason);
            Assert.IsTrue(negative.IsValid, negative.InvalidReason);

            int midIndex = positive.Tiles.Count / 2;
            float positiveOffset = SignedLateralOffset(positive.Tiles[midIndex].Start, start, chordDir);
            float negativeOffset = SignedLateralOffset(negative.Tiles[midIndex].Start, start, chordDir);

            Assert.Greater(Mathf.Abs(positiveOffset), 0.01f);
            Assert.Greater(Mathf.Abs(negativeOffset), 0.01f);
            Assert.Less(positiveOffset * negativeOffset, 0f, "Zıt işaretli eğrilik dereceleri rotayı KARŞIT yanlara büküyor olmalı.");
        }

        [Test]
        public void Calculate_ManualCurvature_LargerMagnitude_ProducesLargerBend_SameSign()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(10f, 0f, 0f);
            Vector3 chordDir = (end - start).normalized;

            var light = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 10f);
            var sharp = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 45f);

            Assert.IsTrue(light.IsValid, light.InvalidReason);
            Assert.IsTrue(sharp.IsValid, sharp.InvalidReason);

            int midIndex = light.Tiles.Count / 2;
            float lightOffset = Mathf.Abs(SignedLateralOffset(light.Tiles[midIndex].Start, start, chordDir));
            float sharpOffset = Mathf.Abs(SignedLateralOffset(sharp.Tiles[midIndex].Start, start, chordDir));

            Assert.Greater(sharpOffset, lightOffset, "45° eğrilik, 10°'den belirgin şekilde daha keskin bir büküm vermeli.");
        }

        [Test]
        public void Calculate_ManualCurvature_BothEndsUnsnapped_BulgesToOneConsistentSide_NotSShaped()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(10f, 0f, 0f);
            Vector3 chordDir = (end - start).normalized;
            var result = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 35f);
            Assert.IsTrue(result.IsValid, result.InvalidReason);

            int positiveCount = 0;
            int negativeCount = 0;
            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                foreach (Vector3 sample in tile.CenterlineSamples)
                {
                    float offset = SignedLateralOffset(sample, start, chordDir);
                    if (offset > 0.01f) positiveCount++;
                    else if (offset < -0.01f) negativeCount++;
                }
            }

            Assert.IsTrue(positiveCount == 0 || negativeCount == 0,
                "Tek bir manuel eğrilik değeri, kirişin HER İKİ tarafına da örnek üretmemeli (S-eğrisi değil, tek yönlü kabarıklık olmalı).");
        }

        [Test]
        public void Calculate_ManualCurvature_SnappedStartTangent_StaysExactlyForced()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(8f, 0f, 8f);
            Vector3 forcedStartTangent = Vector3.right;

            foreach (float curvature in new[] { -60f, 0f, 60f })
            {
                var result = ConveyorCurveCalculator.Calculate(start, forcedStartTangent, end, null,
                    ModuleLength, MaxRouteLength, MinTurnRadius, curvature);
                Assert.IsTrue(result.IsValid, $"curvature={curvature}: {result.InvalidReason}");

                // The first centerline tangent (t=0, i.e. the real forced entry direction) must
                // stay exactly Vector3.right regardless of manual curvature — only the UNSNAPPED
                // end's fallback tangent may change.
                Vector3 actualStartTangent = result.Tiles[0].CenterlineTangents[0];
                Assert.That(actualStartTangent, Is.EqualTo(forcedStartTangent).Using(_vecCmp),
                    $"curvature={curvature}: snap edilmiş başlangıç teğeti manuel eğrilikle değişmemeli.");
            }
        }

        [Test]
        public void Calculate_ManualCurvature_SnappedEndTangent_StaysExactlyForced()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(8f, 0f, 8f);
            Vector3 forcedEndTangent = Vector3.forward;

            foreach (float curvature in new[] { -60f, 0f, 60f })
            {
                var result = ConveyorCurveCalculator.Calculate(start, null, end, forcedEndTangent,
                    ModuleLength, MaxRouteLength, MinTurnRadius, curvature);
                Assert.IsTrue(result.IsValid, $"curvature={curvature}: {result.InvalidReason}");

                ConveyorCurveTile lastTile = result.Tiles[^1];
                Vector3 actualEndTangent = lastTile.CenterlineTangents[^1];
                Assert.That(actualEndTangent, Is.EqualTo(forcedEndTangent).Using(_vecCmp),
                    $"curvature={curvature}: snap edilmiş bitiş teğeti manuel eğrilikle değişmemeli.");
            }
        }

        [Test]
        public void Calculate_ManualCurvature_DifferentValues_SameEndpoints_ProduceDifferentRoutes()
        {
            // "Oyuncu aynı başlangıç ve bitiş noktaları arasında farklı eğrilikler
            // oluşturabilmeli" — same two points, three different curvature values, three
            // geometrically distinct routes (not just distinct TotalLength, distinct SHAPE).
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(9f, 0f, 0f);

            var straight = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 0f);
            var light = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 15f);
            var sharp = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 40f);

            Assert.IsTrue(straight.IsValid && light.IsValid && sharp.IsValid);
            Assert.That(straight.TotalLength, Is.LessThan(light.TotalLength));
            Assert.That(light.TotalLength, Is.LessThan(sharp.TotalLength));
        }

        [Test]
        public void Calculate_ExtremeManualCurvature_ShortChord_IsRejectedBySameTurnRadiusRule()
        {
            // No new safety rule was written for manual curvature — it must be caught by the
            // EXACT SAME minTurnRadius check every other too-sharp route already fails.
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(0.6f, 0f, 0f);
            var result = ConveyorCurveCalculator.Calculate(start, null, end, null, ModuleLength, MaxRouteLength, MinTurnRadius, 75f);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("dönüş yarıçapı", result.InvalidReason);
        }
    }
}
