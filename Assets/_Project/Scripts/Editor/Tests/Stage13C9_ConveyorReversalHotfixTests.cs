using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Items;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13C.9, "yön değiştirme hotfix") Covers the real bug found during the
    /// user's own manual acceptance test of Stage 13C.3's direction reversal: a free-standing,
    /// player-built line's genuinely open end (no downstream receiver at all) held an item
    /// IsAutomated forever once it arrived, because TryHandOff treated "no receiver" exactly
    /// like "receiver busy/full". CarryableItem.CanInteract requires !IsAutomated, so the
    /// player could never pick that item back up — the segment stayed IsOccupied forever,
    /// which in turn made ConveyorLineReversal.TryReverseLine refuse to ever reverse that
    /// line again (its own, correct, pre-existing "no reversing an occupied line" rule).
    /// That is the exact "yön değişmiyor, çalışmayı bırakıyor" the user reported — not a bug
    /// in the reversal algorithm itself (which these tests also cover, since no EditMode
    /// coverage existed for it at all before this stage).
    ///
    /// The fix (ConveyorSegment.TryHandOff + CarryableItem.ReleaseFromDeadEnd) surfaced a
    /// second, narrower bug while being verified live: releasing the item exactly at the
    /// segment's own end point leaves it sitting inside that same segment's own
    /// TryAutoDetectDroppedItem box, so the very next Update() immediately re-swallowed it —
    /// an infinite release/re-accept loop. _lastReleasedOccupant exists specifically to
    /// break that loop without touching TryAccept/TryAcceptAtProgress's existing contract.</summary>
    public class Stage13C9_ConveyorReversalHotfixTests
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

        /// <summary>Puts a segment straight into "riding an occupant that just reached
        /// progress 1" without actually stepping Update() for real — TryHandOff only reads
        /// _occupant/_nextReceiver, so this is the same state Update() would have produced,
        /// reached directly for test speed/determinism.</summary>
        private void SetOccupantAtEnd(ConveyorSegment segment, CarryableItem item)
        {
            TestUtils.SetPrivateField(segment, "_occupant", item);
            TestUtils.SetPrivateField(segment, "_progress", 1f);
            // Real TryAcceptAtProgress always calls this too — mirrors the actual accept
            // path's IsAutomated/kinematic state instead of only touching the private fields.
            item.BeginAutomatedTransport(item.transform.position);
        }

        private object GetPrivateField(object target, string name) =>
            target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(target);

        private sealed class DummyInteractor : Shiftworks.Core.Interaction.IInteractor
        {
            public Transform HoldPoint => null;
            public Collider BodyCollider => null;
        }

        // --- The core hotfix: a genuinely receiver-less dead end must release, not jam ---

        [Test]
        public void TryHandOff_WithNoNextReceiver_ReleasesOccupantInsteadOfHoldingForever()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(segment, item);

            TestUtils.InvokeMethod(segment, "TryHandOff");

            Assert.IsFalse(segment.IsOccupied, "A free line's open end must not hold its item forever once there is genuinely nothing to hand off to.");
            Assert.IsFalse(item.IsAutomated, "The released item must become normal, player-pickable physics again.");
            Assert.IsTrue(item.CanInteract(new DummyInteractor()), "This is exactly the bug: before the fix, CanInteract stayed false forever (IsAutomated never cleared), so the player could never reclaim the item.");
        }

        [Test]
        public void TryHandOff_WithBusyNextReceiver_StillHoldsPositionUnchanged()
        {
            ConveyorSegment downstream = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            CarryableItem blocker = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(downstream, blocker); // downstream is itself full

            ConveyorSegment upstream = CreateSegment(Vector3.zero, Vector3.forward * 2f, downstream);
            CarryableItem riding = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(upstream, riding);

            TestUtils.InvokeMethod(upstream, "TryHandOff");

            Assert.IsTrue(upstream.IsOccupied, "A busy/full downstream (as opposed to no downstream at all) must still back-pressure exactly as before this stage — the fix only changes the null-receiver case.");
            Assert.IsTrue(riding.IsAutomated, "The item must still be held/automated while genuinely waiting its turn.");
        }

        // --- The loop found while fixing the above: don't re-swallow what you just released ---

        [Test]
        public void ReleasedDeadEndItem_IsNotImmediatelyReSwallowedBySameSegment()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(segment, item);

            TestUtils.InvokeMethod(segment, "TryHandOff");
            Assert.IsFalse(segment.IsOccupied, "Precondition: the item was released.");

            Physics.SyncTransforms();
            TestUtils.InvokeMethod(segment, "TryAutoDetectDroppedItem");

            Assert.IsFalse(segment.IsOccupied, "The segment's own detection box always contains its own release point — without the guard this re-accepts the same item forever (an infinite release/re-swallow loop), observed live via MCP Play Mode before this fix.");
            Assert.IsFalse(item.IsAutomated);
        }

        [Test]
        public void ReleasedDeadEndItem_IsDetectedAgainAfterBeingPickedUpAndDroppedOnce()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(segment, item);
            TestUtils.InvokeMethod(segment, "TryHandOff");

            // Player reclaims it and sets it back down in the exact same spot — a genuine
            // new placement, which must be detected normally again, not exempted forever.
            // The memo only clears when TryAutoDetectDroppedItem itself observes the item
            // mid-held (exactly like Update() ticking every frame in real play — it runs
            // every frame this segment is empty, which spans many frames of the player
            // actually carrying the item, not just the instant before/after); calling it
            // once while held reproduces that real-gameplay timing instead of skipping
            // straight from "released" to "dropped again" within a single frame.
            var holder = new DummyInteractor();
            item.Interact(holder);
            Physics.SyncTransforms();
            TestUtils.InvokeMethod(segment, "TryAutoDetectDroppedItem");

            item.Drop();
            Physics.SyncTransforms();

            TestUtils.InvokeMethod(segment, "TryAutoDetectDroppedItem");

            Assert.IsTrue(segment.IsOccupied, "Once the item was genuinely picked up and set back down, the one-shot self-exemption must have cleared — this is a fresh drop, not the same automatic release.");
            Assert.IsTrue(item.IsAutomated);
        }

        [Test]
        public void ReleasedDeadEndItem_DifferentItemDroppedOnSameSegment_IsStillDetectedNormally()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem released = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(segment, released);
            TestUtils.InvokeMethod(segment, "TryHandOff");

            CarryableItem freshDrop = CreateLooseItem(new Vector3(0.1f, 0f, 1.9f));
            Physics.SyncTransforms();
            TestUtils.InvokeMethod(segment, "TryAutoDetectDroppedItem");

            Assert.IsTrue(segment.IsOccupied, "The self-exemption must be scoped to the exact released item, never to the segment as a whole.");
            Assert.AreSame(freshDrop, GetPrivateField(segment, "_occupant"), "A different, never-released item must be picked up normally even while the old one is still exempted.");
        }

        // --- Baseline reversal coverage: none existed before this stage ---

        [Test]
        public void TryReverseLine_OnSingleFreeSegment_SwapsStartAndEnd()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            bool ok = ConveyorLineReversal.TryReverseLine(new[] { segment },
                new IConveyorConnectable[] { segment }, out string reason);

            Assert.IsTrue(ok, reason);
            var points = segment.GetConnectionPoints();
            Assert.That(points[0].WorldPosition, Is.EqualTo(Vector3.forward * 2f), "Input must now be at the old end point.");
            Assert.That(points[1].WorldPosition, Is.EqualTo(Vector3.zero), "Output must now be at the old start point.");
        }

        [Test]
        public void TryReverseLine_RefusesWhileLineIsOccupied()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(Vector3.forward * 2f);
            SetOccupantAtEnd(segment, item);

            bool ok = ConveyorLineReversal.TryReverseLine(new[] { segment },
                new IConveyorConnectable[] { segment }, out string reason);

            Assert.IsFalse(ok, "An occupied line must never be reversed.");
            Assert.IsNotEmpty(reason);
        }

        [Test]
        public void TryReverseLine_RefusesWhenOutputFeedsRealExternalEquipment()
        {
            GameObject machineGo = Track(new GameObject("FakeMachine"));
            FakeReceiver machineOwner = machineGo.AddComponent<FakeReceiver>();
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f, machineOwner);

            bool ok = ConveyorLineReversal.TryReverseLine(new[] { segment },
                new IConveyorConnectable[] { segment }, out string reason);

            Assert.IsFalse(ok, "A line wired to real equipment is never 'free' — only a standalone player-built line may be manually reversed.");
            Assert.IsNotEmpty(reason);
        }

        /// <summary>Minimal real IConveyorReceiver so ConveyorSegment.GetConnectionPoints'
        /// outputConnected/ConnectedTarget (which cast nextReceiverBehaviour to this exact
        /// interface) see a genuinely wired, non-segment receiver — a FakeConnectionOwner
        /// (plain MonoBehaviour, used elsewhere for pure identity) deliberately does NOT
        /// implement this, so it wouldn't exercise the "connected to real equipment" branch.</summary>
        private sealed class FakeReceiver : MonoBehaviour, IConveyorReceiver
        {
            public bool TryAccept(CarryableItem item) => false;
        }
    }
}
