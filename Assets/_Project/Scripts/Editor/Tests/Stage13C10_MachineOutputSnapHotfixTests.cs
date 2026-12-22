using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13C.10) "Makine çıkışı snap hotfix" — covers the two pure, EditMode-
    /// testable pieces of the fix: ConveyorConnectionFinder.TryFindSnapTargetAlongRay (lets the
    /// player snap directly onto a connection point just by looking near it, at any height, not
    /// only onto whatever a floor raycast happens to land near) and ConveyorCurveCalculator's
    /// widened, still-bounded height gate (MaxHeightPerHorizontalMetre). The live-raycast/
    /// occlusion/build-mode-wiring side of the fix (ConveyorPlacementController.TryAcquirePoint/
    /// HasLineOfSight) has no scene-free pure form to test here — see
    /// docs/STAGE_13C_AUTONOMOUS_ACCEPTANCE.md Bölüm 17 for its live MCP Play Mode verification.
    /// Reuses FakeConnectable/FakeConnectionOwner from Stage13C_ConveyorConnectionFinderTests.cs
    /// (same assembly, same namespace) rather than redefining equivalent test doubles.</summary>
    public class Stage13C10_MachineOutputSnapHotfixTests
    {
        [Test]
        public void TryFindSnapTargetAlongRay_FindsElevatedPointWellAboveAnyFloorRaycast()
        {
            // The exact real-world shape of the bug: a machine's Output sits ~1.45m up, far
            // above anything a floor-seeking raycast could ever land within snapDistance of.
            var machine = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("machine:out", ConnectionPointKind.Output,
                        new Vector3(0f, 1.45f, 5f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { machine }, new Vector3(0f, 1.45f, 0f), Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out ConveyorConnectionPoint match, out _);

            Assert.IsTrue(found, "Looking straight at an elevated Output must snap to it even though no floor raycast is involved.");
            Assert.AreEqual("machine:out", match.ConnectionId);
        }

        [Test]
        public void TryFindSnapTargetAlongRay_IgnoresCandidateBeyondMaxDistance()
        {
            var farMachine = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("far:out", ConnectionPointKind.Output,
                        new Vector3(0f, 0f, 20f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { farMachine }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out _, out _);

            Assert.IsFalse(found, "A candidate past maxDistance along the ray must never be offered.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_IgnoresCandidateBehindRayOrigin()
        {
            var behind = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("behind:out", ConnectionPointKind.Output,
                        new Vector3(0f, 0f, -3f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { behind }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out _, out _);

            Assert.IsFalse(found, "A candidate behind the ray origin (negative t) must never be offered.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_IgnoresCandidateFarFromRayLine()
        {
            var offToTheSide = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("side:out", ConnectionPointKind.Output,
                        new Vector3(5f, 0f, 5f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { offToTheSide }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out _, out _);

            Assert.IsFalse(found, "A candidate 5m off the ray's line must be well outside a 0.75m snap radius.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_SkipsAlreadyConnectedOutput()
        {
            var machine = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("machine:out", ConnectionPointKind.Output,
                        new Vector3(0f, 0f, 5f), Vector3.forward, true, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { machine }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out _, out _);

            Assert.IsFalse(found, "An already-connected Output must never be offered, same rule as the floor-point search.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_PicksClosestToRayAmongMultipleCandidates()
        {
            var farFromRay = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("far:out", ConnectionPointKind.Output,
                        new Vector3(0.5f, 0f, 5f), Vector3.forward, false, null),
                }
            };
            var onRay = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("near:out", ConnectionPointKind.Output,
                        new Vector3(0.1f, 0f, 5f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { farFromRay, onRay }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Output, 0.75f, out ConveyorConnectionPoint match, out _);

            Assert.IsTrue(found);
            Assert.AreEqual("near:out", match.ConnectionId, "The candidate closer to the ray's own line must win.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_TravelDirectionIsNegatedForInput()
        {
            var machineInput = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("machine:in", ConnectionPointKind.Input,
                        new Vector3(0f, 0f, 5f), Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { machineInput }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Input, 0.75f, out _, out Vector3 travelDirection);

            Assert.IsTrue(found);
            Assert.That(travelDirection, Is.EqualTo(Vector3.back),
                "Same convention as TryFindSnapTarget: travel direction arriving at an Input is the negation of its outward normal.");
        }

        [Test]
        public void TryFindSnapTargetAlongRay_SkipsInputAlreadyTargetedBySomeOtherOutput()
        {
            var upstreamSegment = new GameObject("Stage13C10_UpstreamSegmentOwner").AddComponent<FakeConnectionOwner>();

            var occupiedInput = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("occupied:in", ConnectionPointKind.Input,
                        new Vector3(0f, 0f, 5f), Vector3.back, false, upstreamSegment),
                }
            };
            var alreadyWiredSource = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("segment:out", ConnectionPointKind.Output,
                        new Vector3(0f, 0f, 4f), Vector3.forward, true, null, upstreamSegment),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTargetAlongRay(
                new IConveyorConnectable[] { occupiedInput, alreadyWiredSource }, Vector3.zero, Vector3.forward,
                10f, ConnectionPointKind.Input, 0.75f, out _, out _);

            Assert.IsFalse(found, "An Input some Output already targets must be skipped by the ray search too.");

            Object.DestroyImmediate(upstreamSegment.gameObject);
        }

        // -----------------------------------------------------------------
        // ConveyorCurveCalculator's widened, still-bounded height gate.
        // -----------------------------------------------------------------

        private const float ModuleLength = 2f;
        private const float MaxRouteLength = 30f;
        private const float MinTurnRadius = 1.5f;

        [Test]
        public void Calculate_HeightDifferenceExactlyAtBound_IsAccepted()
        {
            // 5m horizontal * 0.5 ratio = 2.5m allowed rise, used exactly.
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(5f, 2.5f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);
        }

        [Test]
        public void Calculate_HeightDifferenceJustOverBound_IsRejected()
        {
            var result = ConveyorCurveCalculator.Calculate(Vector3.zero, null, new Vector3(5f, 2.6f, 0f), null,
                ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsFalse(result.IsValid);
            StringAssert.Contains("Yükseklik", result.InvalidReason);
        }

        [Test]
        public void Calculate_SlopedRoute_TilesInterpolateHeightMonotonically()
        {
            var result = ConveyorCurveCalculator.Calculate(new Vector3(0f, 1.45f, 0f), null,
                new Vector3(0f, 0.5f, 3.6f), null, ModuleLength, MaxRouteLength, MinTurnRadius);

            Assert.IsTrue(result.IsValid, result.InvalidReason);

            float previousY = result.Tiles[0].Start.y;
            foreach (ConveyorCurveTile tile in result.Tiles)
            {
                Assert.That(tile.Start.y, Is.LessThanOrEqualTo(previousY + 0.001f),
                    "A machine-output-to-storage-input style drop must descend monotonically, never dip back up.");
                previousY = tile.End.y;
            }
        }
    }
}
