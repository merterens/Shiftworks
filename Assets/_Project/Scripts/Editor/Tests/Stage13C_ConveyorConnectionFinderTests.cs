using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Machines;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>Minimal IConveyorConnectable test double — a plain C# object (no GameObject,
    /// no MonoBehaviour) so ConveyorConnectionFinder.TryFindSnapTarget's matching logic can be
    /// exercised in EditMode without touching the scene at all. FakeOwner stands in for the
    /// "Object owner"/"MonoBehaviour connectedTarget" identity the real struct needs.</summary>
    public class FakeConnectable : IConveyorConnectable
    {
        public ConveyorConnectionPoint[] Points;

        public IReadOnlyList<ConveyorConnectionPoint> GetConnectionPoints() => Points;
    }

    /// <summary>Empty MonoBehaviour stand-in for ConnectedTarget/Owner identity in tests below
    /// — a real ConveyorSegment/MachineController can't be AddComponent'd without also wiring
    /// their required Transform fields (their Awake() would NullReferenceException), and these
    /// tests only need object identity, never real conveyor behavior.</summary>
    public class FakeConnectionOwner : MonoBehaviour
    {
    }

    public class Stage13C_ConveyorConnectionFinderTests
    {
        [Test]
        public void TryFindSnapTarget_FindsFreeOutputWithinRange()
        {
            var feeder = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("feeder:out", ConnectionPointKind.Output,
                        new Vector3(5f, 0f, 0f), Vector3.right, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(new IConveyorConnectable[] { feeder },
                new Vector3(5.2f, 0f, 0f), ConnectionPointKind.Output, 0.75f,
                out ConveyorConnectionPoint match, out Vector3 travelDirection);

            Assert.IsTrue(found);
            Assert.AreEqual("feeder:out", match.ConnectionId);
            Assert.That(travelDirection, Is.EqualTo(Vector3.right));
        }

        [Test]
        public void TryFindSnapTarget_IgnoresPointsOutsideSnapDistance()
        {
            var feeder = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("feeder:out", ConnectionPointKind.Output,
                        new Vector3(5f, 0f, 0f), Vector3.right, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(new IConveyorConnectable[] { feeder },
                new Vector3(8f, 0f, 0f), ConnectionPointKind.Output, 0.75f,
                out _, out _);

            Assert.IsFalse(found);
        }

        [Test]
        public void TryFindSnapTarget_SkipsAlreadyConnectedOutput()
        {
            var machine = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("machine:out", ConnectionPointKind.Output,
                        Vector3.zero, Vector3.forward, true, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(new IConveyorConnectable[] { machine },
                Vector3.zero, ConnectionPointKind.Output, 0.75f, out _, out _);

            Assert.IsFalse(found, "An already-connected Output must never be offered as a snap target.");
        }

        [Test]
        public void TryFindSnapTarget_SkipsInputAlreadyTargetedBySomeOtherOutput()
        {
            // ConnectedTarget must be a MonoBehaviour (see ConveyorConnectionPoint).
            var upstreamSegment = new GameObject("UpstreamSegmentOwner").AddComponent<FakeConnectionOwner>();

            var unoccupiedInput = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("free:in", ConnectionPointKind.Input,
                        new Vector3(10f, 0f, 0f), Vector3.back, false, upstreamSegment),
                }
            };

            // Nothing in this list has upstreamSegment as a ConnectedTarget yet, so its input
            // must be reported free.
            bool foundFree = ConveyorConnectionFinder.TryFindSnapTarget(
                new IConveyorConnectable[] { unoccupiedInput },
                new Vector3(10f, 0f, 0f), ConnectionPointKind.Input, 0.75f, out _, out _);
            Assert.IsTrue(foundFree, "An Input nothing currently targets must be reported free.");

            var alreadyWiredSource = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("segment:out", ConnectionPointKind.Output,
                        new Vector3(9f, 0f, 0f), Vector3.right, true, null, upstreamSegment),
                }
            };

            bool foundOccupied = ConveyorConnectionFinder.TryFindSnapTarget(
                new IConveyorConnectable[] { unoccupiedInput, alreadyWiredSource },
                new Vector3(10f, 0f, 0f), ConnectionPointKind.Input, 0.75f, out _, out _);
            Assert.IsFalse(foundOccupied,
                "Once some Output's ConnectedTarget is upstreamSegment, its Input point must be skipped as occupied.");

            Object.DestroyImmediate(upstreamSegment.gameObject);
        }

        [Test]
        public void TryFindSnapTarget_InputTravelDirectionIsNegatedOutwardNormal()
        {
            var machineInput = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("machine:in", ConnectionPointKind.Input,
                        Vector3.zero, Vector3.forward, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(new IConveyorConnectable[] { machineInput },
                Vector3.zero, ConnectionPointKind.Input, 0.75f, out ConveyorConnectionPoint match, out Vector3 travelDirection);

            Assert.IsTrue(found);
            Assert.That(travelDirection, Is.EqualTo(Vector3.back),
                "Travel direction arriving at an Input must be the negation of its outward-facing normal.");
        }

        [Test]
        public void TryFindSnapTarget_PicksClosestAmongMultipleCandidates()
        {
            var far = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("far:out", ConnectionPointKind.Output,
                        new Vector3(0.6f, 0f, 0f), Vector3.right, false, null),
                }
            };
            var near = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("near:out", ConnectionPointKind.Output,
                        new Vector3(0.2f, 0f, 0f), Vector3.right, false, null),
                }
            };

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(new IConveyorConnectable[] { far, near },
                Vector3.zero, ConnectionPointKind.Output, 0.75f, out ConveyorConnectionPoint match, out _);

            Assert.IsTrue(found);
            Assert.AreEqual("near:out", match.ConnectionId);
        }

        [Test]
        public void WouldCreateCycle_DetectsLoopThroughExistingForwardChain()
        {
            // B currently feeds C (B:Output.ConnectedTarget == C). Wiring a brand-new line from
            // C back to B (startOwner=C, endOwner=B) would close C -> (new line) -> B -> C.
            var ownerB = new GameObject("OwnerB").AddComponent<FakeConnectionOwner>();
            var ownerC = new GameObject("OwnerC").AddComponent<FakeConnectionOwner>();

            var connectableB = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("b:out", ConnectionPointKind.Output,
                        Vector3.zero, Vector3.forward, true, ownerB, ownerC),
                }
            };

            bool wouldLoop = ConveyorConnectionFinder.WouldCreateCycle(
                new IConveyorConnectable[] { connectableB }, ownerC, ownerB);

            Assert.IsTrue(wouldLoop, "Wiring C's output into B's input must be rejected: B already feeds C.");

            Object.DestroyImmediate(ownerB.gameObject);
            Object.DestroyImmediate(ownerC.gameObject);
        }

        [Test]
        public void WouldCreateCycle_AllowsJoiningTwoUnrelatedChains()
        {
            var ownerA = new GameObject("OwnerA").AddComponent<FakeConnectionOwner>();
            var ownerB = new GameObject("OwnerB").AddComponent<FakeConnectionOwner>();
            var ownerD = new GameObject("OwnerD").AddComponent<FakeConnectionOwner>();

            // A feeds B; D feeds nothing. Joining A's output into D's input is a normal
            // line-extension, not a cycle.
            var connectableA = new FakeConnectable
            {
                Points = new[]
                {
                    new ConveyorConnectionPoint("a:out", ConnectionPointKind.Output,
                        Vector3.zero, Vector3.forward, true, ownerA, ownerB),
                }
            };

            bool wouldLoop = ConveyorConnectionFinder.WouldCreateCycle(
                new IConveyorConnectable[] { connectableA }, ownerA, ownerD);

            Assert.IsFalse(wouldLoop);

            Object.DestroyImmediate(ownerA.gameObject);
            Object.DestroyImmediate(ownerB.gameObject);
            Object.DestroyImmediate(ownerD.gameObject);
        }

        [Test]
        public void WouldCreateCycle_FalseWhenEitherOwnerIsNull()
        {
            Assert.IsFalse(ConveyorConnectionFinder.WouldCreateCycle(new IConveyorConnectable[0], null, null));
        }

        // ---------------------------------------------------------------
        // (Stage 13C post-closure fix) IsInputOccupied + MachineController/OutputStorage
        // GetConnectionPoints() now reporting real Input occupancy.
        // ---------------------------------------------------------------

        private static ConveyorSegment CreateRealSegment(string name, Vector3 start, Vector3 end)
        {
            var segmentGo = new GameObject(name);
            var startGo = new GameObject("Start");
            startGo.transform.SetParent(segmentGo.transform);
            startGo.transform.position = start;
            var endGo = new GameObject("End");
            endGo.transform.SetParent(segmentGo.transform);
            endGo.transform.position = end;

            ConveyorSegment segment = segmentGo.AddComponent<ConveyorSegment>();
            typeof(ConveyorSegment).GetField("startPoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(segment, startGo.transform);
            typeof(ConveyorSegment).GetField("endPoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(segment, endGo.transform);
            return segment;
        }

        private static void SetNextReceiver(ConveyorSegment segment, MonoBehaviour receiver)
        {
            typeof(ConveyorSegment).GetField("nextReceiverBehaviour", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(segment, receiver);
        }

        private static RawMaterialFeeder CreateRealFeeder(string name, Vector3 spawnPosition, MonoBehaviour receiver)
        {
            var feederGo = new GameObject(name);
            var spawnGo = new GameObject("Spawn");
            spawnGo.transform.SetParent(feederGo.transform);
            spawnGo.transform.position = spawnPosition;

            feederGo.AddComponent<BoxCollider>();
            RawMaterialFeeder feeder = feederGo.AddComponent<RawMaterialFeeder>();
            typeof(RawMaterialFeeder).GetField("spawnPoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(feeder, spawnGo.transform);
            typeof(RawMaterialFeeder).GetField("outputReceiverBehaviour", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(feeder, receiver);
            return feeder;
        }

        private static MachineController CreateRealMachine(string name)
        {
            var machineGo = new GameObject(name);
            machineGo.AddComponent<BoxCollider>();
            return machineGo.AddComponent<MachineController>();
        }

        [Test]
        public void IsInputOccupied_ReturnsFalse_ForOwnerNothingFeeds()
        {
            // Must be a real IConveyorReceiver (MachineController here) — a plain
            // FakeConnectionOwner can never be a legitimate ConnectedTarget in the first
            // place (ConveyorSegment/RawMaterialFeeder's own outputConnected check casts to
            // IConveyorReceiver), so it would trivially report "free" without exercising
            // IsInputOccupied's real scan logic.
            MachineController owner = CreateRealMachine("FreeOwner");

            Assert.IsFalse(ConveyorConnectionFinder.IsInputOccupied(owner));

            Object.DestroyImmediate(owner.gameObject);
        }

        [Test]
        public void IsInputOccupied_ReturnsTrue_WhenConveyorSegmentOutputTargetsOwner()
        {
            MachineController owner = CreateRealMachine("FedOwner");
            // Positioned well away from owner's own transform so the only thing nearby a
            // caller could possibly match is owner's own point, never upstream's unrelated
            // (and, by design, always-free) Input point at its own start.
            ConveyorSegment upstream = CreateRealSegment("Upstream", new Vector3(50f, 0f, 0f), new Vector3(50f, 0f, 2f));
            SetNextReceiver(upstream, owner);

            Assert.IsTrue(ConveyorConnectionFinder.IsInputOccupied(owner),
                "An owner targeted by a real ConveyorSegment's Output must be reported occupied.");

            Object.DestroyImmediate(owner.gameObject);
            Object.DestroyImmediate(upstream.gameObject);
        }

        [Test]
        public void IsInputOccupied_ReturnsTrue_WhenRawMaterialFeederOutputTargetsOwner()
        {
            MachineController owner = CreateRealMachine("FedOwner2");
            RawMaterialFeeder feeder = CreateRealFeeder("Feeder", new Vector3(50f, 0f, 0f), owner);

            Assert.IsTrue(ConveyorConnectionFinder.IsInputOccupied(owner),
                "An owner targeted by a real RawMaterialFeeder's Output must be reported occupied.");

            Object.DestroyImmediate(owner.gameObject);
            Object.DestroyImmediate(feeder.gameObject);
        }

        [Test]
        public void MachineController_GetConnectionPoints_InputReportsFree_WhenNothingFeedsIt()
        {
            var machineGo = new GameObject("TestMachine");
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();

            ConveyorConnectionPoint input = FindInput(machine.GetConnectionPoints());

            Assert.IsFalse(input.IsConnected, "A machine input nothing feeds must report free.");

            Object.DestroyImmediate(machineGo);
        }

        [Test]
        public void MachineController_GetConnectionPoints_InputReportsConnected_WhenFedByUpstreamSegment()
        {
            var machineGo = new GameObject("TestMachine2");
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();
            ConveyorSegment upstream = CreateRealSegment("Upstream2", Vector3.zero, Vector3.forward * 2f);
            SetNextReceiver(upstream, machine);

            ConveyorConnectionPoint input = FindInput(machine.GetConnectionPoints());

            Assert.IsTrue(input.IsConnected,
                "A machine input fed by a real upstream ConveyorSegment must report connected — this is the Stage 13C post-closure fix.");

            Object.DestroyImmediate(machineGo);
            Object.DestroyImmediate(upstream.gameObject);
        }

        [Test]
        public void OutputStorage_GetConnectionPoints_InputReportsConnected_WhenFedByUpstreamSegment()
        {
            var storageGo = new GameObject("TestStorage");
            storageGo.AddComponent<BoxCollider>();
            Shiftworks.Conveyors.OutputStorage storage = storageGo.AddComponent<Shiftworks.Conveyors.OutputStorage>();
            ConveyorSegment upstream = CreateRealSegment("Upstream3", Vector3.zero, Vector3.forward * 2f);
            SetNextReceiver(upstream, storage);

            ConveyorConnectionPoint input = FindInput(storage.GetConnectionPoints());

            Assert.IsTrue(input.IsConnected,
                "A storage input fed by a real upstream ConveyorSegment must report connected — this is the Stage 13C post-closure fix.");

            Object.DestroyImmediate(storageGo);
            Object.DestroyImmediate(upstream.gameObject);
        }

        [Test]
        public void TryFindSnapTarget_SkipsOccupiedMachineInput_UsingRealSceneScan()
        {
            var machineGo = new GameObject("TestMachine3");
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();
            // Upstream's own start (its Input point, by design always reported free) is kept
            // far from the machine on purpose — otherwise a search near the machine would
            // find upstream's unrelated, coincidentally-nearby free Input instead of
            // correctly finding nothing, which is not what this test is about.
            ConveyorSegment upstream = CreateRealSegment("Upstream4", new Vector3(50f, 0f, 0f), machine.transform.position);
            SetNextReceiver(upstream, machine);

            IReadOnlyList<IConveyorConnectable> connectables = new IConveyorConnectable[] { machine, upstream };
            ConveyorConnectionPoint machineInput = FindInput(machine.GetConnectionPoints());

            bool found = ConveyorConnectionFinder.TryFindSnapTarget(connectables, machineInput.WorldPosition,
                ConnectionPointKind.Input, 2f, out _, out _);

            Assert.IsFalse(found,
                "A second conveyor must not be able to snap onto a machine input a real upstream segment already feeds.");

            Object.DestroyImmediate(machineGo);
            Object.DestroyImmediate(upstream.gameObject);
        }

        [Test]
        public void MachineController_GetConnectionPoints_DoesNotMutateBufferedInputCount()
        {
            var machineGo = new GameObject("TestMachine4");
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();

            machine.GetConnectionPoints();
            machine.GetConnectionPoints();

            Assert.AreEqual(0, machine.BufferedInputCount,
                "Reading connection points is a pure query and must never touch multi-input batching state.");

            Object.DestroyImmediate(machineGo);
        }

        private static ConveyorConnectionPoint FindInput(IReadOnlyList<ConveyorConnectionPoint> points)
        {
            foreach (ConveyorConnectionPoint point in points)
            {
                if (point.Kind == ConnectionPointKind.Input)
                {
                    return point;
                }
            }

            Assert.Fail("Expected an Input connection point but found none.");
            return default;
        }
    }
}
