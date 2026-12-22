using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Power;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13C.4) Coverage for Decision 5: length-based/module-count-independent
    /// conveyor power demand, PowerManager's always-live re-validation (the "never re-checks
    /// once granted" bug fix), and the new per-type usage breakdown the power panel reads.</summary>
    public class Stage13C_ConveyorPowerTests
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
        }

        private T Track<T>(T obj) where T : Object
        {
            _spawned.Add(obj);
            return obj;
        }

        /// <summary>Unlike Stage13_0_RegressionTests.CreateSegment, this explicitly re-invokes
        /// Awake() AFTER startPoint/endPoint are set, so _segmentLength (which PowerDemandKw
        /// now depends on for a player-placed segment) is guaranteed correct regardless of
        /// whatever AddComponent's own implicit Awake call saw before the fields existed.</summary>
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

        /// <summary>Unlike the production ConveyorSegment.ClearOccupant (which calls
        /// Destroy(), a Play-Mode-only operation meant for its real save/load-restore
        /// caller), this test helper just blanks the private _occupant field directly — the
        /// occupant GameObjects here are already tracked and cleaned up via
        /// Object.DestroyImmediate in TearDown.</summary>
        private static void ClearOccupantForTest(ConveyorSegment segment)
        {
            TestUtils.SetPrivateField(segment, "_occupant", null);
            TestUtils.SetPrivateField(segment, "_progress", 0f);
        }

        private PowerManager CreatePowerManager(float capacityKw)
        {
            GameObject go = Track(new GameObject("TestPowerManager"));
            PowerManager manager = go.AddComponent<PowerManager>();
            TestUtils.SetPrivateField(manager, "initialCapacityKw", capacityKw);
            manager.RestoreUpgradeState(false);
            return manager;
        }

        [Test]
        public void PowerDemandKw_ForPlayerPlacedSegment_IsLengthTimesCoefficient()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            segment.MarkAsPlayerPlaced("id", "def", "line", 20f, powerPerMeterKw: 0.1f);

            Assert.AreEqual(0.4f, segment.PowerDemandKw, 0.0001f,
                "4m x 0.1 kW/m için PowerDemandKw tam olarak 0.4 kW olmalı.");
        }

        [Test]
        public void MarkAsPlayerPlaced_RecomputesLengthFromCurrentTransforms_NotStaleAwakeValue()
        {
            // Regression guard for a live-discovered bug: ConveyorPlacementController.
            // PlaceModule instantiates the prefab at its default (ModuleLength) geometry —
            // Awake() runs synchronously during Instantiate and caches THAT length — then
            // applies a tile-matching localScale AFTERWARDS, which moves endPoint's world
            // position but never recomputes the already-cached _segmentLength. Simulate the
            // exact same order here: build at the prefab's "default" 2m, then move endPoint
            // to represent the scale having been applied to stretch the tile to 6m, THEN mark
            // as player-placed (mirroring PlaceModule calling MarkAsPlayerPlaced after its own
            // scale assignment).
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            Transform endPoint = (Transform)typeof(ConveyorSegment)
                .GetField("endPoint", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .GetValue(segment);
            endPoint.position = Vector3.forward * 6f;

            segment.MarkAsPlayerPlaced("id", "def", "line", 30f, powerPerMeterKw: 0.1f);

            Assert.AreEqual(0.6f, segment.PowerDemandKw, 0.0001f,
                "MarkAsPlayerPlaced sonrası PowerDemandKw, Awake'in önbelleğe aldığı eski 2m'yi değil, güncel 6m'lik gerçek mesafeyi yansıtmalı.");
        }

        [Test]
        public void PowerDemandKw_SceneBakedSegment_KeepsOriginalFlatValue()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 0.5f);

            // Never MarkAsPlayerPlaced'd — must ignore length entirely, exactly like before
            // Stage 13C.4 (regression guard for the existing starter line).
            Assert.AreEqual(0.5f, segment.PowerDemandKw, 0.0001f);
        }

        [Test]
        public void PowerDemandKw_SameTotalLength_IsIndependentOfModuleCount()
        {
            // One 6m line as a single segment vs. the same 6m split into three 2m segments —
            // Decision 5: "aynı tip+uzunluktaki konveyörler modül sayısından bağımsız olarak
            // aynı tüketimi üretmeli."
            ConveyorSegment single = CreateSegment(Vector3.zero, Vector3.forward * 6f);
            single.MarkAsPlayerPlaced("single", "def", "lineA", 30f, powerPerMeterKw: 0.1f);

            ConveyorSegment tileA = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            tileA.MarkAsPlayerPlaced("a", "def", "lineB", 10f, powerPerMeterKw: 0.1f);
            ConveyorSegment tileB = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            tileB.MarkAsPlayerPlaced("b", "def", "lineB", 10f, powerPerMeterKw: 0.1f);
            ConveyorSegment tileC = CreateSegment(Vector3.forward * 4f, Vector3.forward * 6f);
            tileC.MarkAsPlayerPlaced("c", "def", "lineB", 10f, powerPerMeterKw: 0.1f);

            float splitTotal = tileA.PowerDemandKw + tileB.PowerDemandKw + tileC.PowerDemandKw;

            Assert.AreEqual(single.PowerDemandKw, splitTotal, 0.0001f,
                "3 modüle bölünmüş 6m'lik hat, tek parça 6m'lik hatla aynı toplam tüketimi üretmeli.");
        }

        [Test]
        public void RequestPower_AlwaysRevalidatesAgainstManager_NeverCachesPastARevoke()
        {
            // Regression guard for the fixed bug: once granted, the OLD code's
            // `if (HasPower) return true;` short-circuit meant the segment never asked
            // PowerManager again, so a grant revoked out from under it (PowerManager.
            // ReleasePower, simulating a future capacity-shrink/ priority-preemption path)
            // would never be noticed. TryAccept is the only public surface that calls the
            // now-private RequestPower, so it's exercised through that.
            PowerManager powerManager = CreatePowerManager(capacityKw: 1f);
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 1f);

            GameObject itemGo = Track(new GameObject("TestItem"));
            itemGo.AddComponent<Rigidbody>();
            itemGo.AddComponent<BoxCollider>();
            Shiftworks.Items.CarryableItem firstItem = itemGo.AddComponent<Shiftworks.Items.CarryableItem>();
            TestUtils.InvokeAwake(firstItem);

            Assert.IsTrue(segment.TryAccept(firstItem), "İlk kabul, kapasite varken başarılı olmalı.");
            Assert.IsTrue(segment.HasPower);

            // Simulate the grant being pulled out from under this specific consumer, exactly
            // as a future capacity-shrink/preemption mechanism would.
            powerManager.ReleasePower(segment);

            // Clear the occupant so a second TryAccept call can exercise RequestPower again
            // without the unrelated back-pressure check masking the result.
            ClearOccupantForTest(segment);

            GameObject secondItemGo = Track(new GameObject("TestItem2"));
            secondItemGo.AddComponent<Rigidbody>();
            secondItemGo.AddComponent<BoxCollider>();
            Shiftworks.Items.CarryableItem secondItem = secondItemGo.AddComponent<Shiftworks.Items.CarryableItem>();
            TestUtils.InvokeAwake(secondItem);

            // Capacity is still 1kW and nothing else holds a grant, so this should actually
            // re-acquire successfully — the real point of this test is the NEXT assertion:
            // that HasPower reflects a FRESH call, not a stale cached true.
            bool secondAccepted = segment.TryAccept(secondItem);
            Assert.IsTrue(secondAccepted, "Serbest kapasite varken yeniden talep başarılı olmalı.");

            // Now actually starve it: a second consumer takes the only available capacity,
            // and this segment's own grant is pulled again.
            GameObject otherConsumerGo = Track(new GameObject("OtherConsumer"));
            FakeConsumer otherConsumer = new FakeConsumer { PowerDemandKw = 1f };
            powerManager.ReleasePower(segment);
            Assert.IsTrue(powerManager.TryRequestPower(otherConsumer), "Diğer tüketici boş kapasiteyi alabilmeli.");

            ClearOccupantForTest(segment);
            GameObject thirdItemGo = Track(new GameObject("TestItem3"));
            thirdItemGo.AddComponent<Rigidbody>();
            thirdItemGo.AddComponent<BoxCollider>();
            Shiftworks.Items.CarryableItem thirdItem = thirdItemGo.AddComponent<Shiftworks.Items.CarryableItem>();
            TestUtils.InvokeAwake(thirdItem);

            bool thirdAccepted = segment.TryAccept(thirdItem);
            Assert.IsFalse(thirdAccepted,
                "Kapasite artık başka bir tüketici tarafından kullanılıyorken, önceden güç almış segment yine de kabul etti — düzeltilen hata geri geldi.");
            Assert.IsFalse(segment.HasPower, "HasPower, az önce kaybedilen bir tahsisi hâlâ true gösteriyor.");
        }

        [Test]
        public void GetUsedCapacityForType_OnlySumsTheRequestedConsumerType()
        {
            PowerManager powerManager = CreatePowerManager(capacityKw: 10f);

            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 4f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            segment.MarkAsPlayerPlaced("id", "def", "line", 20f, powerPerMeterKw: 0.1f);
            // PowerDemandKw is now 0.4 kW; grant it explicitly for this manager instance
            // (segment's own Awake already registered/looked up a DIFFERENT manager via
            // FindFirstObjectByType before this one was wired in).
            Assert.IsTrue(powerManager.TryRequestPower(segment));

            FakeConsumer machine = new FakeConsumer { PowerDemandKw = 4f };
            Assert.IsTrue(powerManager.TryRequestPower(machine));

            Assert.AreEqual(0.4f, powerManager.GetUsedCapacityForType<ConveyorSegment>(), 0.0001f,
                "Sadece ConveyorSegment türündeki tüketicilerin toplamı dönmeli.");
            Assert.AreEqual(4.4f, powerManager.UsedCapacityKw, 0.0001f,
                "Genel UsedCapacityKw hâlâ her iki tüketiciyi de içermeli.");
        }

        private class FakeConsumer : IPowerConsumer
        {
            public float PowerDemandKw { get; set; }
        }
    }
}
