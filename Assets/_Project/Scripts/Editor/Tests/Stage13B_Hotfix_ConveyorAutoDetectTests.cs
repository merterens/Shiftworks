using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Items;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(13B hotfix regression) Covers the bug reported after 13B's manual playtest:
    /// a player-built conveyor line never moved a manually-dropped item at all, because
    /// ConveyorSegment.TryAccept was only ever reached through an upstream hand-off
    /// (another segment's TryHandOff or RawMaterialFeeder) — nothing detected a loose item
    /// the player placed directly onto the belt by hand. See ConveyorSegment.
    /// TryAutoDetectDroppedItem's own doc comment for the full story; these tests exercise
    /// that private method directly (same reflection-based pattern TestUtils already uses
    /// for Awake) since it is pure per-segment logic with no Play Mode dependency — Physics.
    /// OverlapBoxNonAlloc against real EditMode colliders works the same way Unity's own
    /// Editor-time physics queries always have, with no running simulation needed.</summary>
    public class Stage13B_Hotfix_ConveyorAutoDetectTests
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

        private ConveyorSegment CreateSegment(Vector3 start, Vector3 end)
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
            // Forces the physics broadphase to pick up this position (and to drop any
            // previous test's just-DestroyImmediate'd collider at a reused world position)
            // immediately instead of on whatever the next implicit sync point would be —
            // the exact same staleness this stage's own Play Mode investigation found.
            Physics.SyncTransforms();
            return item;
        }

        private void RunAutoDetect(ConveyorSegment segment)
        {
            Physics.SyncTransforms();
            TestUtils.InvokeMethod(segment, "TryAutoDetectDroppedItem");
        }

        [Test]
        public void TryAutoDetect_PicksUpLooseItemRestingOnBeltSurface()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(new Vector3(0f, 0.1f, 1f));

            RunAutoDetect(segment);

            Assert.IsTrue(segment.IsOccupied, "A loose, unheld item resting on the belt must be auto-accepted.");
            Assert.IsTrue(item.IsAutomated, "TryAutoDetectDroppedItem must route through the real TryAccept/BeginAutomatedTransport path.");
        }

        [Test]
        public void TryAutoDetect_IgnoresItemCurrentlyHeldByPlayer()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateLooseItem(new Vector3(0f, 0.1f, 1f));
            var holder = new DummyInteractor();
            item.Interact(holder);

            RunAutoDetect(segment);

            Assert.IsFalse(segment.IsOccupied, "An item the player is actively carrying must never be snatched onto a belt.");
        }

        [Test]
        public void TryAutoDetect_IgnoresItemOutsideTheDetectionBox()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CreateLooseItem(new Vector3(5f, 0.1f, 1f));

            RunAutoDetect(segment);

            Assert.IsFalse(segment.IsOccupied, "An item far from this segment's own belt must not be pulled onto it.");
        }

        [Test]
        public void TryAutoDetect_NeverFiresWhileSegmentAlreadyHasAnOccupant()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem first = CreateLooseItem(new Vector3(0f, 0.1f, 0.5f));
            CarryableItem second = CreateLooseItem(new Vector3(0f, 0.1f, 1.5f));

            RunAutoDetect(segment);
            Assert.IsTrue(segment.IsOccupied);
            Assert.IsTrue(first.IsAutomated);
            Assert.IsFalse(second.IsAutomated, "Only one item may occupy a segment at a time.");

            // Update() itself re-guards this (TryAutoDetectDroppedItem is only ever called
            // while _occupant == null) — calling the method directly here proves TryAccept's
            // own IsOccupied check is still the backstop even if that call site ever changed.
            RunAutoDetect(segment);
            Assert.IsFalse(second.IsAutomated, "A second dropped item must never be accepted while the belt is already carrying one.");
        }

        private sealed class DummyInteractor : Shiftworks.Core.Interaction.IInteractor
        {
            public Transform HoldPoint => null;
            public Collider BodyCollider => null;
        }
    }
}
