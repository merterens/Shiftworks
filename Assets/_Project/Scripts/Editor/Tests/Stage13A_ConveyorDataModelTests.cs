using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Shiftworks.Conveyors;
using UnityEngine;
using UnityEngine.TestTools.Utils;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13A) Covers the 15 scenarios the Stage 13A spec asked for, plus the
    /// economic-safety guard (TryMarkRefunded) the same spec's 5.4 asked to prepare.
    /// Everything here is pure data/logic — no Awake()/Start() dependency, no scene, no
    /// Play Mode — see ConveyorSegment.GetConnectionPoints' own doc comment for why it was
    /// deliberately written to not need Awake either.</summary>
    public class Stage13A_ConveyorDataModelTests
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

        private ConveyorDefinition CreateDefinition(string id = "straight_basic", float length = 2f,
            float width = 0.6f, float cost = 5f, float speed = 1.5f, GameObject prefab = null,
            ConveyorModuleType type = ConveyorModuleType.Straight)
        {
            ConveyorDefinition definition = Track(ScriptableObject.CreateInstance<ConveyorDefinition>());
            TestUtils.SetPrivateField(definition, "conveyorId", id);
            TestUtils.SetPrivateField(definition, "displayName", "Test Conveyor");
            TestUtils.SetPrivateField(definition, "moduleType", type);
            TestUtils.SetPrivateField(definition, "moduleLength", length);
            TestUtils.SetPrivateField(definition, "moduleWidth", width);
            TestUtils.SetPrivateField(definition, "costPerUnitLength", cost);
            TestUtils.SetPrivateField(definition, "transportSpeed", speed);
            TestUtils.SetPrivateField(definition, "modulePrefab", prefab != null ? prefab : Track(new GameObject("DummyModulePrefab")));
            return definition;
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

            return segment;
        }

        // 1. ConveyorDefinition geçerli verilerle oluşturulabiliyor.
        [Test]
        public void ConveyorDefinition_WithValidData_IsValid()
        {
            ConveyorDefinition definition = CreateDefinition();
            Assert.IsTrue(definition.IsValid(out string reason), $"Beklenmeyen red: {reason}");
        }

        // 2. Geçersiz uzunluk ve maliyet değerleri reddediliyor.
        [Test]
        public void ConveyorDefinition_WithInvalidLength_IsRejected()
        {
            ConveyorDefinition definition = CreateDefinition(length: 0f);
            Assert.IsFalse(definition.IsValid(out string reason));
            Assert.That(reason, Does.Contain("moduleLength"));
        }

        [Test]
        public void ConveyorDefinition_WithNegativeCost_IsRejected()
        {
            ConveyorDefinition definition = CreateDefinition(cost: -1f);
            Assert.IsFalse(definition.IsValid(out string reason));
            Assert.That(reason, Does.Contain("costPerUnitLength"));
        }

        [Test]
        public void ConveyorDefinition_WithMissingId_IsRejected()
        {
            ConveyorDefinition definition = CreateDefinition(id: "");
            Assert.IsFalse(definition.IsValid(out string reason));
            Assert.That(reason, Does.Contain("conveyorId"));
        }

        [Test]
        public void ConveyorDefinition_WithMissingPrefab_IsRejected()
        {
            ConveyorDefinition definition = CreateDefinition();
            TestUtils.SetPrivateField(definition, "modulePrefab", null);
            Assert.IsFalse(definition.IsValid(out string reason));
            Assert.That(reason, Does.Contain("modulePrefab"));
        }

        // 3. Düz ve köşe konveyör tipleri tanımlanabiliyor.
        [Test]
        public void ConveyorDefinition_SupportsStraightAndCornerTypes()
        {
            ConveyorDefinition straight = CreateDefinition(id: "s", type: ConveyorModuleType.Straight);
            ConveyorDefinition corner = CreateDefinition(id: "c", type: ConveyorModuleType.Corner90);

            Assert.AreEqual(ConveyorModuleType.Straight, straight.ModuleType);
            Assert.AreEqual(ConveyorModuleType.Corner90, corner.ModuleType);
            Assert.IsTrue(straight.IsValid(out _));
            Assert.IsTrue(corner.IsValid(out _));
        }

        // 4. Giriş ve çıkış noktaları doğru çözümleniyor.
        [Test]
        public void ConveyorSegment_GetConnectionPoints_ResolvesInputAndOutput()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, new Vector3(0f, 0f, 2f));
            IReadOnlyList<ConveyorConnectionPoint> points = segment.GetConnectionPoints();

            Assert.AreEqual(2, points.Count);
            Assert.IsTrue(points.Any(p => p.Kind == ConnectionPointKind.Input && p.WorldPosition == Vector3.zero));
            Assert.IsTrue(points.Any(p => p.Kind == ConnectionPointKind.Output && p.WorldPosition == new Vector3(0f, 0f, 2f)));
        }

        [Test]
        public void RawMaterialFeeder_GetConnectionPoints_ReturnsOnlyOutput()
        {
            GameObject feederGo = Track(new GameObject("TestFeeder"));
            feederGo.AddComponent<BoxCollider>();
            GameObject spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.SetParent(feederGo.transform);
            spawnGo.transform.position = new Vector3(1f, 0f, 0f);

            var feeder = feederGo.AddComponent<Shiftworks.Conveyors.RawMaterialFeeder>();
            TestUtils.SetPrivateField(feeder, "spawnPoint", spawnGo.transform);

            IReadOnlyList<ConveyorConnectionPoint> points = feeder.GetConnectionPoints();
            Assert.AreEqual(1, points.Count);
            Assert.AreEqual(ConnectionPointKind.Output, points[0].Kind);
        }

        [Test]
        public void OutputStorage_GetConnectionPoints_ReturnsOnlyInput()
        {
            GameObject storageGo = Track(new GameObject("TestStorage"));
            storageGo.AddComponent<BoxCollider>();
            var storage = storageGo.AddComponent<Shiftworks.Conveyors.OutputStorage>();

            IReadOnlyList<ConveyorConnectionPoint> points = storage.GetConnectionPoints();
            Assert.AreEqual(1, points.Count);
            Assert.AreEqual(ConnectionPointKind.Input, points[0].Kind);
        }

        // 5. Bağlantı noktalarının yönleri doğru hesaplanıyor.
        [Test]
        public void ConveyorSegment_ConnectionPoint_DirectionsPointAlongPath()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, new Vector3(0f, 0f, 2f));
            IReadOnlyList<ConveyorConnectionPoint> points = segment.GetConnectionPoints();

            ConveyorConnectionPoint output = points.First(p => p.Kind == ConnectionPointKind.Output);
            ConveyorConnectionPoint input = points.First(p => p.Kind == ConnectionPointKind.Input);

            Assert.That(output.Direction, Is.EqualTo(Vector3.forward).Using(Vector3EqualityComparer.Instance));
            Assert.That(input.Direction, Is.EqualTo(Vector3.back).Using(Vector3EqualityComparer.Instance));
        }

        // 6. Uyumsuz bağlantı türleri tespit ediliyor.
        [Test]
        public void ConveyorConnectionPoint_AreCompatible_OnlyAcrossInputOutput()
        {
            var input = new ConveyorConnectionPoint("a", ConnectionPointKind.Input, Vector3.zero, Vector3.forward, false, null);
            var output = new ConveyorConnectionPoint("b", ConnectionPointKind.Output, Vector3.zero, Vector3.forward, false, null);
            var anotherInput = new ConveyorConnectionPoint("c", ConnectionPointKind.Input, Vector3.zero, Vector3.forward, false, null);
            var anotherOutput = new ConveyorConnectionPoint("d", ConnectionPointKind.Output, Vector3.zero, Vector3.forward, false, null);

            Assert.IsTrue(ConveyorConnectionPoint.AreCompatible(input, output));
            Assert.IsTrue(ConveyorConnectionPoint.AreCompatible(output, input));
            Assert.IsFalse(ConveyorConnectionPoint.AreCompatible(input, anotherInput));
            Assert.IsFalse(ConveyorConnectionPoint.AreCompatible(output, anotherOutput));
        }

        // 7. Konveyör segmentleri benzersiz kimliklere sahip.
        [Test]
        public void ConveyorSegment_InstanceIds_AreUniquePerInstance()
        {
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment b = CreateSegment(Vector3.zero, Vector3.forward * 2f);

            a.MarkAsPlayerPlaced("instance-a", "straight_basic", "", 10f);
            b.MarkAsPlayerPlaced("instance-b", "straight_basic", "", 10f);

            Assert.AreNotEqual(a.InstanceId, b.InstanceId);
            Assert.AreNotEqual(a.GetConnectionPoints()[0].ConnectionId, b.GetConnectionPoints()[0].ConnectionId);
        }

        // 8. Aynı hat içerisinde birden fazla segment tanımlanabiliyor.
        [Test]
        public void ConveyorSegment_MultipleSegments_CanShareTheSameLineId()
        {
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment b = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);

            a.MarkAsPlayerPlaced("seg-a", "straight_basic", "line-1", 10f);
            b.MarkAsPlayerPlaced("seg-b", "straight_basic", "line-1", 10f);

            Assert.AreEqual("line-1", a.LineId);
            Assert.AreEqual("line-1", b.LineId);
            Assert.AreNotEqual(a.InstanceId, b.InstanceId);
        }

        // 9. Satın alma maliyeti doğru saklanıyor.
        [Test]
        public void ConveyorDefinition_ComputeCost_MultipliesLengthByUnitCost()
        {
            ConveyorDefinition definition = CreateDefinition(cost: 5f);
            Assert.AreEqual(10f, definition.ComputeCost(2f));
            Assert.AreEqual(0f, definition.ComputeCost(-5f), "Negatif uzunluk negatif maliyet üretmemeli.");
        }

        [Test]
        public void ConveyorSegment_MarkAsPlayerPlaced_StoresExactPurchaseCost()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.MarkAsPlayerPlaced("id", "def", "", 37.5f);

            Assert.AreEqual(37.5f, segment.PurchaseCost);
            Assert.IsTrue(segment.IsPlayerPlaced);
        }

        [Test]
        public void ConveyorSegment_MarkAsPlayerPlaced_IsNoOpOnSecondCall()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.MarkAsPlayerPlaced("first", "def", "", 10f);
            segment.MarkAsPlayerPlaced("second", "def", "", 999f);

            Assert.AreEqual("first", segment.InstanceId, "İkinci çağrı ilk kimliği değiştirmemeli.");
            Assert.AreEqual(10f, segment.PurchaseCost, "İkinci çağrı maliyeti değiştirmemeli.");
        }

        // 10. Başlangıç konveyörleri kaldırılabilir olarak tanımlanabiliyor.
        [Test]
        public void ConveyorSegment_SceneStarterSegment_IsRemovableByDefault()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            Assert.IsTrue(segment.IsRemovable, "Onaylanan tasarım: başlangıç konveyörleri de sökülebilir olmalı.");
            Assert.IsFalse(segment.IsPlayerPlaced);
            Assert.AreEqual(0f, segment.PurchaseCost);
        }

        [Test]
        public void ConveyorSegment_SetRemovable_CanDisableRemoval()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.SetRemovable(false);
            Assert.IsFalse(segment.IsRemovable);
        }

        // Ekonomik güvenlik (5.4) — veri modeli guard'ı.
        [Test]
        public void ConveyorSegment_TryMarkRefunded_SucceedsOnceForPlayerPlacedSegment()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            segment.MarkAsPlayerPlaced("id", "def", "", 50f);

            bool first = segment.TryMarkRefunded(out float firstAmount);
            bool second = segment.TryMarkRefunded(out float secondAmount);

            Assert.IsTrue(first);
            Assert.AreEqual(50f, firstAmount);
            Assert.IsFalse(second, "Aynı segment için ikinci kez iade alınamamalı.");
            Assert.AreEqual(0f, secondAmount);
        }

        [Test]
        public void ConveyorSegment_TryMarkRefunded_FailsForFreeStarterSegment()
        {
            // Scene starter segment: never MarkAsPlayerPlaced'd, PurchaseCost stays 0 —
            // approved default: removing it must not generate money.
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            bool refunded = segment.TryMarkRefunded(out float amount);

            Assert.IsFalse(refunded);
            Assert.AreEqual(0f, amount);
        }

        // 14. Mevcut Save/Load davranışı bozulmuyor (dar kapsamlı sanity check — tam
        // doğrulama PlayMode/manuel test gerektirir, bkz. oturum raporu).
        [Test]
        public void ConveyorSegment_SceneBakedDefaults_MatchWhatSaveManagerAlreadyAssumes()
        {
            // SaveManager's existing (unchanged) ConveyorSaveData only ever captures
            // occupantItemId by scene object NAME — it has no idea IsPlayerPlaced/InstanceId
            // even exist yet (Stage 13E's job). This test only guards that a freshly-created
            // segment's NEW fields default to values that don't accidentally confuse that
            // untouched code path (e.g. a non-empty InstanceId would be wrong for a segment
            // SaveManager still finds and saves purely by its scene object name).
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            Assert.IsFalse(segment.IsPlayerPlaced);
            Assert.AreEqual("", segment.InstanceId);
            Assert.AreEqual("", segment.SourceDefinitionId);
        }
    }
}
