using NUnit.Framework;
using Shiftworks.Conveyors;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Shiftworks.Tests.EditMode
{
    public class Stage13B_ConveyorRouteCalculatorTests
    {
        private const float ModuleLength = 2f;
        private const float MaxRouteLength = 30f;
        private readonly Vector3EqualityComparer _vecCmp = new(0.001f);

        [Test]
        public void Calculate_StraightAlongX_IsValidWithSingleRunNoCorner()
        {
            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(6f, 0f, 0f), ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            Assert.IsFalse(result.HasCorner);
            Assert.AreEqual(1, result.Runs.Count);
            Assert.That(result.TotalLength, Is.EqualTo(6f).Within(0.001f));
        }

        [Test]
        public void Calculate_StraightAlongZ_IsValidWithSingleRunNoCorner()
        {
            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(0f, 0f, 5f), ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            Assert.IsFalse(result.HasCorner);
            Assert.AreEqual(1, result.Runs.Count);
            Assert.That(result.TotalLength, Is.EqualTo(5f).Within(0.001f));
        }

        [Test]
        public void Calculate_DiagonalPoints_ProducesSingleCornerLRoute()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(6f, 0f, 4f);
            var result = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            Assert.IsTrue(result.HasCorner);
            Assert.AreEqual(2, result.Runs.Count);

            Vector3 expectedCorner = new Vector3(end.x, start.y, start.z);
            Assert.That(result.CornerPoint, Is.EqualTo(expectedCorner).Using(_vecCmp));
            Assert.That(result.TotalLength, Is.EqualTo(10f).Within(0.001f)); // 6 + 4
        }

        [Test]
        public void Calculate_LRoute_IsRoutedXFirstThenZ_Deterministically()
        {
            Vector3 start = new Vector3(1f, 0f, 1f);
            Vector3 end = new Vector3(4f, 0f, 9f);

            var first = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);
            var second = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);

            // Deterministic: same inputs always produce the exact same route.
            Assert.AreEqual(first.HasCorner, second.HasCorner);
            Assert.That(first.CornerPoint, Is.EqualTo(second.CornerPoint).Using(_vecCmp));
            Assert.That(first.TotalLength, Is.EqualTo(second.TotalLength).Within(0.0001f));

            // "X first, then Z": corner keeps start's Z and end's X.
            Assert.That(first.CornerPoint, Is.EqualTo(new Vector3(end.x, start.y, start.z)).Using(_vecCmp));
            Assert.That(first.Runs[0].Start, Is.EqualTo(start).Using(_vecCmp));
            Assert.That(first.Runs[0].End, Is.EqualTo(first.CornerPoint).Using(_vecCmp));
            Assert.That(first.Runs[1].Start, Is.EqualTo(first.CornerPoint).Using(_vecCmp));
            Assert.That(first.Runs[1].End, Is.EqualTo(end).Using(_vecCmp));
        }

        [Test]
        public void Calculate_DifferentHeights_IsRejected()
        {
            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(5f, 2f, 0f), ModuleLength, MaxRouteLength);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("yükseklik", result.InvalidReason);
        }

        [Test]
        public void Calculate_TooShortRoute_IsRejected()
        {
            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(0.1f, 0f, 0f), ModuleLength, MaxRouteLength);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("kısa", result.InvalidReason);
        }

        [Test]
        public void Calculate_RouteLongerThanMax_IsRejected()
        {
            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(50f, 0f, 0f), ModuleLength, MaxRouteLength);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("uzun", result.InvalidReason);
        }

        [Test]
        public void Calculate_ZeroOrNegativeModuleLength_IsRejected()
        {
            var zero = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(5f, 0f, 0f), 0f, MaxRouteLength);
            var negative = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(5f, 0f, 0f), -1f, MaxRouteLength);

            Assert.IsFalse(zero.IsValid);
            Assert.IsFalse(negative.IsValid);
        }

        [Test]
        public void Calculate_StraightRun_TilesContiguouslyStartToEnd()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(7f, 0f, 0f); // not an exact multiple of ModuleLength (2)
            var result = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            ConveyorRouteRun run = result.Runs[0];
            Assert.GreaterOrEqual(run.ModuleCount, 1);

            Assert.That(run.TileStart(0), Is.EqualTo(start).Using(_vecCmp));
            Assert.That(run.TileEnd(run.ModuleCount - 1), Is.EqualTo(end).Using(_vecCmp));

            for (int i = 0; i < run.ModuleCount - 1; i++)
            {
                Assert.That(run.TileEnd(i), Is.EqualTo(run.TileStart(i + 1)).Using(_vecCmp),
                    $"Tile {i}'s end must exactly meet tile {i + 1}'s start.");
            }
        }

        [Test]
        public void Calculate_LRoute_BothRunsTileContiguously()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(5f, 0f, 3f);
            var result = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            foreach (ConveyorRouteRun run in result.Runs)
            {
                for (int i = 0; i < run.ModuleCount - 1; i++)
                {
                    Assert.That(run.TileEnd(i), Is.EqualTo(run.TileStart(i + 1)).Using(_vecCmp));
                }
            }
        }

        [Test]
        public void Calculate_ShortRunShorterThanOneModule_StillProducesExactlyOneTile()
        {
            Vector3 start = Vector3.zero;
            Vector3 end = new Vector3(0.6f, 0f, 0f); // shorter than ModuleLength (2), but above MinRouteLength
            var result = ConveyorRouteCalculator.Calculate(start, end, ModuleLength, MaxRouteLength);

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(1, result.Runs[0].ModuleCount);
            Assert.That(result.Runs[0].TileStart(0), Is.EqualTo(start).Using(_vecCmp));
            Assert.That(result.Runs[0].TileEnd(0), Is.EqualTo(end).Using(_vecCmp));
        }

        [Test]
        public void ConveyorDefinition_ComputeCost_MatchesTotalRouteLengthTimesUnitCost()
        {
            var definition = ScriptableObject.CreateInstance<ConveyorDefinition>();
            var so = new UnityEditor.SerializedObject(definition);
            so.FindProperty("costPerUnitLength").floatValue = 5f;
            so.ApplyModifiedPropertiesWithoutUndo();

            var result = ConveyorRouteCalculator.Calculate(Vector3.zero, new Vector3(6f, 0f, 4f), ModuleLength, MaxRouteLength);
            float cost = definition.ComputeCost(result.TotalLength);

            Assert.That(cost, Is.EqualTo(10f * 5f).Within(0.01f));
            Object.DestroyImmediate(definition);
        }
    }
}
