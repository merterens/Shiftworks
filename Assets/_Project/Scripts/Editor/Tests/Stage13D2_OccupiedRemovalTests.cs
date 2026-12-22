using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Items;
using Shiftworks.Machines;
using Shiftworks.Player;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.2, "ürün, bağlantı, elektrik ve ekonomi") Covers the two new
    /// pure/testable pieces this stage introduces on top of Stage 13D.1's removal
    /// infrastructure: ConveyorSegment.ReleaseOccupantForRemoval (physically drops an occupant
    /// back to normal physics instead of deleting it, and disables the segment's own Update()
    /// so it can never re-swallow what it just released during Destroy()'s deferred-to-
    /// end-of-frame window) and ConveyorRemovalController's generalized DetachUpstreamReference
    /// (Stage 13D.1's version only cleared an upstream ConveyorSegment's own Output reference;
    /// this stage found that a RawMaterialFeeder or MachineController feeding directly into a
    /// removed segment was NEVER cleared, which would throw MissingReferenceException on that
    /// feeder/machine's own next Update()/production tick — a real crash risk any occupied-line
    /// removal test is now exercising for the first time).
    ///
    /// Deliberately does NOT attempt to unit-test ConveyorRemovalController.ConfirmRemoval
    /// itself here — it calls Destroy() (not DestroyImmediate), which Unity refuses to run
    /// outside Play Mode; that full end-to-end flow is verified via real MCP Play Mode testing
    /// instead, same discipline Stage 13D.1's own test file already documented.</summary>
    public class Stage13D2_OccupiedRemovalTests
    {
        private List<Object> _spawned;

        [SetUp]
        public void SetUp() => _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (Object obj in _spawned)
            {
                if (obj != null)
                {
                    Object.DestroyImmediate(obj);
                }
            }

            _spawned.Clear();
            Physics.SyncTransforms();
        }

        private T Track<T>(T obj) where T : Object
        {
            _spawned.Add(obj);
            return obj;
        }

        private ConveyorSegment CreateSegment(Vector3 start, Vector3 end, Object nextReceiver = null)
        {
            GameObject segmentGo = Track(new GameObject("TestSegment"));
            GameObject startGo = new GameObject("StartPoint");
            startGo.transform.SetParent(segmentGo.transform);
            startGo.transform.position = start;
            GameObject endGo = new GameObject("EndPoint");
            endGo.transform.SetParent(segmentGo.transform);
            endGo.transform.position = end;

            ConveyorSegment segment = segmentGo.AddComponent<ConveyorSegment>();
            TestUtils.SetPrivateField(segment, "startPoint", startGo.transform);
            TestUtils.SetPrivateField(segment, "endPoint", endGo.transform);
            if (nextReceiver != null)
            {
                TestUtils.SetPrivateField(segment, "nextReceiverBehaviour", nextReceiver);
            }

            TestUtils.InvokeAwake(segment);
            return segment;
        }

        private CarryableItem CreateLooseItem(Vector3 position)
        {
            GameObject go = Track(new GameObject("LooseItem"));
            go.AddComponent<BoxCollider>();
            go.AddComponent<Rigidbody>();
            CarryableItem item = go.AddComponent<CarryableItem>();
            TestUtils.InvokeAwake(item);
            go.transform.position = position;
            Physics.SyncTransforms();
            return item;
        }

        /// <summary>Same technique Stage 13C.9's own tests use — reaches the "riding an
        /// occupant" state directly via private fields instead of stepping real Update()s.</summary>
        private void SetOccupant(ConveyorSegment segment, CarryableItem item, float progress)
        {
            TestUtils.SetPrivateField(segment, "_occupant", item);
            TestUtils.SetPrivateField(segment, "_progress", progress);
            item.BeginAutomatedTransport(item.transform.position);
        }

        private static object GetPrivateField(object target, string name) =>
            target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(target);

        private RawMaterialFeeder CreateFeeder(Vector3 spawnPosition, Object outputReceiver)
        {
            GameObject feederGo = Track(new GameObject("TestFeeder"));
            feederGo.AddComponent<BoxCollider>();
            GameObject spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.SetParent(feederGo.transform);
            spawnGo.transform.position = spawnPosition;

            RawMaterialFeeder feeder = feederGo.AddComponent<RawMaterialFeeder>();
            TestUtils.SetPrivateField(feeder, "spawnPoint", spawnGo.transform);
            TestUtils.SetPrivateField(feeder, "outputReceiverBehaviour", outputReceiver);
            return feeder;
        }

        private MachineController CreateMachineWithOutput(Vector3 position, Object outputReceiver)
        {
            GameObject machineGo = Track(new GameObject("TestMachine"));
            machineGo.AddComponent<BoxCollider>();
            GameObject outputGo = new GameObject("OutputSpawnPoint");
            outputGo.transform.SetParent(machineGo.transform);
            outputGo.transform.position = position;

            MachineController machine = machineGo.AddComponent<MachineController>();
            TestUtils.SetPrivateField(machine, "outputSpawnPoint", outputGo.transform);
            TestUtils.SetPrivateField(machine, "outputReceiverBehaviour", outputReceiver);
            return machine;
        }

        // --- ConveyorSegment.ReleaseOccupantForRemoval ---

        [Test]
        public void ReleaseOccupantForRemoval_NoOccupant_DisablesSegmentAndStaysEmpty()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            segment.ReleaseOccupantForRemoval();

            Assert.IsFalse(segment.IsOccupied);
            Assert.IsFalse(segment.enabled, "Must always disable Update(), even with nothing to release — the segment is about to be destroyed either way.");
        }

        [Test]
        public void ReleaseOccupantForRemoval_WithOccupant_ReleasesItBackToNormalPhysics()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 1f);
            SetOccupant(segment, item, 0.5f);
            Assume.That(item.IsAutomated, Is.True, "Precondition: the item is riding the belt.");

            segment.ReleaseOccupantForRemoval();

            Assert.IsFalse(item.IsAutomated, "The item must return to normal, player-pickable physics — not stay stuck forever.");
            Assert.IsTrue(item.CanInteract(null), "A released item must be pickable again (same contract ReleaseFromDeadEnd already guarantees at a dead end).");
        }

        [Test]
        public void ReleaseOccupantForRemoval_NeverDestroysTheItem()
        {
            // The whole point of NOT reusing ClearOccupant() — product loss is explicitly
            // forbidden by Stage 13D.2's brief.
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 1f);
            SetOccupant(segment, item, 0.5f);

            segment.ReleaseOccupantForRemoval();

            Assert.IsNotNull(item, "The item GameObject must still exist after release.");
            Assert.IsFalse(item.IsHeld);
        }

        [Test]
        public void ReleaseOccupantForRemoval_ClearsOccupancyAndProgress()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 1f);
            SetOccupant(segment, item, 0.7f);

            segment.ReleaseOccupantForRemoval();

            Assert.IsFalse(segment.IsOccupied);
            Assert.AreEqual(0f, GetPrivateField(segment, "_progress"));
        }

        [Test]
        public void ReleaseOccupantForRemoval_DisablesSegmentsOwnUpdate()
        {
            // The actual fix for the "same-frame re-swallow" risk EK-15.2 documented: with
            // Update() disabled, TryAutoDetectDroppedItem can never run again on this segment,
            // regardless of script execution order within Destroy()'s deferred-to-end-of-frame
            // window.
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 1f);
            SetOccupant(segment, item, 1f);

            segment.ReleaseOccupantForRemoval();

            Assert.IsFalse(segment.enabled);
        }

        [Test]
        public void ReleaseOccupantForRemoval_SetsLastReleasedOccupant_ForDefenseInDepth()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 1f);
            SetOccupant(segment, item, 1f);

            segment.ReleaseOccupantForRemoval();

            Assert.AreSame(item, GetPrivateField(segment, "_lastReleasedOccupant"),
                "Same defense-in-depth pattern Stage 13C.9 already uses for a segment that stays alive — belt and braces alongside disabling Update().");
        }

        // --- ConveyorRemovalController.DetachUpstreamReference (generalized, Stage 13D.2) ---

        private static void InvokeDetachUpstreamReference(ConveyorSegment target)
        {
            // (Stage 13D.3) Promoted to public so NetworkConveyorBuildBridge can call it too —
            // reflection must look up the public, not the (no-longer-existing) non-public
            // overload.
            MethodInfo method = typeof(ConveyorRemovalController).GetMethod("DetachUpstreamReference",
                BindingFlags.Public | BindingFlags.Static);
            method.Invoke(null, new object[] { target });
        }

        [Test]
        public void DetachUpstreamReference_ClearsUpstreamConveyorSegmentOutput()
        {
            ConveyorSegment target = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            ConveyorSegment upstream = CreateSegment(Vector3.zero, Vector3.forward * 2f, target);
            Assume.That(GetPrivateField(upstream, "nextReceiverBehaviour"), Is.Not.Null);

            InvokeDetachUpstreamReference(target);

            Assert.IsNull(GetPrivateField(upstream, "nextReceiverBehaviour"),
                "An upstream segment's Output must be cleared before its target is destroyed.");
        }

        [Test]
        public void DetachUpstreamReference_ClearsRawMaterialFeederOutput()
        {
            // The actual Stage 13D.2 bug fix: Stage 13D.1's DetachUpstreamReference never
            // scanned RawMaterialFeeder at all — removing a segment a feeder fed directly into
            // would leave the feeder's own cached _outputReceiver pointing at a destroyed
            // object, throwing MissingReferenceException on the feeder's very next Update().
            ConveyorSegment target = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            RawMaterialFeeder feeder = CreateFeeder(Vector3.back * 1f, target);
            Assume.That(GetPrivateField(feeder, "outputReceiverBehaviour"), Is.Not.Null);

            InvokeDetachUpstreamReference(target);

            Assert.IsNull(GetPrivateField(feeder, "outputReceiverBehaviour"),
                "A feeder whose Output fed the removed segment must have that reference cleared too.");
        }

        [Test]
        public void DetachUpstreamReference_ClearsMachineControllerOutput()
        {
            // Same bug, second source type: a machine's output can also feed a conveyor
            // segment directly (MachineController.SetOutputReceiver).
            ConveyorSegment target = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            MachineController machine = CreateMachineWithOutput(Vector3.back * 1f, target);
            Assume.That(GetPrivateField(machine, "outputReceiverBehaviour"), Is.Not.Null);

            InvokeDetachUpstreamReference(target);

            Assert.IsNull(GetPrivateField(machine, "outputReceiverBehaviour"),
                "A machine whose Output fed the removed segment must have that reference cleared too.");
        }

        [Test]
        public void DetachUpstreamReference_LeavesUnrelatedOutputReferencesUntouched()
        {
            ConveyorSegment target = CreateSegment(Vector3.forward * 10f, Vector3.forward * 12f);
            ConveyorSegment unrelatedDownstream = CreateSegment(Vector3.forward * 20f, Vector3.forward * 22f);
            ConveyorSegment unrelatedUpstream = CreateSegment(Vector3.forward * 30f, Vector3.forward * 32f, unrelatedDownstream);
            RawMaterialFeeder unrelatedFeeder = CreateFeeder(Vector3.forward * 40f, unrelatedDownstream);
            MachineController unrelatedMachine = CreateMachineWithOutput(Vector3.forward * 50f, unrelatedDownstream);

            InvokeDetachUpstreamReference(target);

            Assert.AreSame(unrelatedDownstream, GetPrivateField(unrelatedUpstream, "nextReceiverBehaviour"));
            Assert.AreSame(unrelatedDownstream, GetPrivateField(unrelatedFeeder, "outputReceiverBehaviour"));
            Assert.AreSame(unrelatedDownstream, GetPrivateField(unrelatedMachine, "outputReceiverBehaviour"));
        }
    }
}
