using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Items;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13C.7, "Bölüm B: Akıllı konveyör yerleştirme") Coverage for the two new
    /// ConveyorSegment members the smart-placement feature added —
    /// ComputeProgressFor/TryAcceptAtProgress — plus a regression check that the pre-existing
    /// TryAccept (now just TryAcceptAtProgress(item, 0f)) still behaves exactly as before.
    /// The PlayerInteractor-side raycast/targeting logic itself needs a live scene and is
    /// covered by the Stage 13C.7 live MCP Play Mode test pass instead (see the stage report),
    /// matching how PlayerInteractor's other input-driven behavior is already handled in this
    /// project.</summary>
    public class Stage13C7_SmartPlacementTests
    {
        private List<Object> _spawned;

        [SetUp]
        public void SetUp()
        {
            _spawned = new List<Object>();
        }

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
            return segment;
        }

        private CarryableItem CreateCarryableItem()
        {
            GameObject go = Track(new GameObject("TestItem"));
            go.AddComponent<Rigidbody>();
            go.AddComponent<BoxCollider>();
            CarryableItem item = go.AddComponent<CarryableItem>();
            TestUtils.InvokeAwake(item);
            return item;
        }

        [Test]
        public void ComputeProgressFor_PointAtStart_ReturnsZero()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.AreEqual(0f, segment.ComputeProgressFor(Vector3.zero), 0.0001f);
        }

        [Test]
        public void ComputeProgressFor_PointAtEnd_ReturnsOne()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.AreEqual(1f, segment.ComputeProgressFor(Vector3.forward * 4f), 0.0001f);
        }

        [Test]
        public void ComputeProgressFor_PointAtMidpoint_ReturnsHalf()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.AreEqual(0.5f, segment.ComputeProgressFor(Vector3.forward * 2f), 0.0001f);
        }

        [Test]
        public void ComputeProgressFor_PointBeyondEnd_ClampsToOne()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.AreEqual(1f, segment.ComputeProgressFor(Vector3.forward * 40f), 0.0001f);
        }

        [Test]
        public void ComputeProgressFor_PointBeforeStart_ClampsToZero()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.AreEqual(0f, segment.ComputeProgressFor(Vector3.back * 40f), 0.0001f);
        }

        [Test]
        public void ComputeProgressFor_OffCenterlinePoint_ProjectsOntoNearestProgress()
        {
            // A point well off to the side of the belt still projects to the right along-belt
            // fraction — exactly what lets a player's slightly-off-center raycast hit still
            // target a sensible progress instead of snapping to 0 or 1 unexpectedly.
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Vector3 offToTheSide = new(2f, 5f, 3f);
            Assert.AreEqual(0.75f, segment.ComputeProgressFor(offToTheSide), 0.0001f);
        }

        [Test]
        public void TryAcceptAtProgress_PlacesItemAtRequestedProgress_NotAlwaysLineStart()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem item = CreateCarryableItem();

            bool accepted = segment.TryAcceptAtProgress(item, 0.5f);

            Assert.IsTrue(accepted);
            Assert.IsTrue(segment.IsOccupied);
            Vector3 expected = Vector3.forward * 2f;
            Assert.Less(Vector3.Distance(expected, item.transform.position), 0.01f,
                "Akıllı yerleştirme ürünü her zaman hattın başlangıcına değil, istenen ilerleme konumuna koymalı.");
        }

        [Test]
        public void TryAcceptAtProgress_ClampsOutOfRangeProgress()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem item = CreateCarryableItem();

            Assert.IsTrue(segment.TryAcceptAtProgress(item, 5f));
            Assert.Less(Vector3.Distance(Vector3.forward * 4f, item.transform.position), 0.01f);
        }

        [Test]
        public void TryAcceptAtProgress_RejectsWhenAlreadyOccupied_SameBackPressureAsTryAccept()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem first = CreateCarryableItem();
            CarryableItem second = CreateCarryableItem();

            Assert.IsTrue(segment.TryAcceptAtProgress(first, 0f));
            Assert.IsFalse(segment.TryAcceptAtProgress(second, 0.5f),
                "Dolu segment akıllı yerleştirme ile de ikinci ürünü kabul etti — back-pressure regresyonu.");
        }

        [Test]
        public void TryAcceptAtProgress_RejectsDuringPowerOutage_SameContractAsTryAccept()
        {
            // (Stage 13C.7 Section 12) Smart placement deliberately does NOT special-case
            // "accept without power and wait" — it reuses the exact same RequestPower gate
            // every other caller already goes through, preserving the existing honest-
            // backpressure contract instead of silently changing it.
            Shiftworks.Power.PowerManager powerManager = CreatePowerManager(0f);
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 1f);
            CarryableItem item = CreateCarryableItem();

            Assert.IsFalse(segment.TryAcceptAtProgress(item, 0.5f));
            Assert.IsFalse(segment.IsOccupied);
        }

        private Shiftworks.Power.PowerManager CreatePowerManager(float capacityKw)
        {
            GameObject go = Track(new GameObject("TestPowerManager"));
            Shiftworks.Power.PowerManager manager = go.AddComponent<Shiftworks.Power.PowerManager>();
            TestUtils.SetPrivateField(manager, "initialCapacityKw", capacityKw);
            manager.RestoreUpgradeState(false);
            return manager;
        }

        [Test]
        public void TryAccept_StillBehavesAsBefore_IsJustProgressZero()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem item = CreateCarryableItem();

            bool accepted = segment.TryAccept(item);

            Assert.IsTrue(accepted);
            Assert.Less(Vector3.Distance(Vector3.zero, item.transform.position), 0.01f,
                "TryAccept (her mevcut çağıran) hâlâ her zaman hattın başlangıcında başlamalı.");
        }

        private sealed class DummyInteractor : Shiftworks.Core.Interaction.IInteractor
        {
            public Transform HoldPoint => null;
            public Collider BodyCollider => null;
        }

        /// <summary>(Stage 13C.7 live-test regression — see the stage report) Reproduces the
        /// EXACT bug a real MCP Play Mode test caught: calling TryAcceptAtProgress on an item
        /// that is STILL held leaves it in a dual-ownership state (segment thinks it has an
        /// occupant, item is still physically in the player's hand) because
        /// CarryableItem.BeginAutomatedTransport silently no-ops while IsHeld is true (a
        /// long-standing guard, unrelated to Stage 13C.7). Documents that guard...</summary>
        [Test]
        public void TryAcceptAtProgress_OnAStillHeldItem_SilentlyDoesNothing_DocumentingWhyDropMustComeFirst()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem item = CreateCarryableItem();
            item.Interact(new DummyInteractor());
            Assert.IsTrue(item.IsHeld);

            bool accepted = segment.TryAcceptAtProgress(item, 0.5f);

            Assert.IsTrue(accepted, "Segment taraflı occupancy/power kapısı geçti (bu testin odaklandığı şey bu değil).");
            Assert.IsFalse(item.IsAutomated,
                "BeginAutomatedTransport hâlâ tutulan bir üründe sessizce hiçbir şey yapmamalı — PlayerInteractor.TryPlaceOnConveyor bu yüzden önce item.Drop() çağırmak ZORUNDA.");
            Assert.IsTrue(item.IsHeld, "Ürün hâlâ oyuncunun elinde kalmalı (sahiplik yarılmamalı).");
        }

        /// <summary>...and that the actual fix (item.Drop() called first — see
        /// PlayerInteractor.TryPlaceOnConveyor) produces the correct, safe, single-ownership
        /// outcome: not held, automated, positioned at the requested progress.</summary>
        [Test]
        public void DropThenTryAcceptAtProgress_OnAHeldItem_TransfersOwnershipCleanly()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            CarryableItem item = CreateCarryableItem();
            item.Interact(new DummyInteractor());

            item.Drop();
            bool accepted = segment.TryAcceptAtProgress(item, 0.5f);

            Assert.IsTrue(accepted);
            Assert.IsFalse(item.IsHeld, "Elden bırakılmalı.");
            Assert.IsTrue(item.IsAutomated, "Konveyöre otomatik taşınan olarak geçmeli.");
            Assert.Less(Vector3.Distance(Vector3.forward * 2f, item.transform.position), 0.01f);
        }

        [Test]
        public void CanAcceptItemNow_MatchesTryAcceptAtProgressGate_OccupiedAndEmpty()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            Assert.IsTrue(segment.CanAcceptItemNow());

            CarryableItem first = CreateCarryableItem();
            segment.TryAcceptAtProgress(first, 0f);
            Assert.IsFalse(segment.CanAcceptItemNow(), "Dolu segment CanAcceptItemNow ile de 'kabul edemez' demeli.");
        }

        [Test]
        public void CanAcceptItemNow_FalseDuringPowerOutage()
        {
            Shiftworks.Power.PowerManager powerManager = CreatePowerManager(0f);
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 1f);

            Assert.IsFalse(segment.CanAcceptItemNow());
        }
    }
}
