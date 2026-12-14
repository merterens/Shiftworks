using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Economy;
using Shiftworks.Factory;
using Shiftworks.Items;
using Shiftworks.Machines;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13.0) Regression coverage for existing systems, added because none
    /// existed before this stage (confirmed: no test assembly anywhere under
    /// Assets/_Project/ prior to this file). Scope is deliberately limited to behavior that
    /// is reachable WITHOUT a live Update() loop or a loaded scene — see the session report
    /// for the full list of what this does NOT cover (Update()-driven belt movement,
    /// RawMaterialFeeder's spawn loop, electricity cutoff/resume over real time, Save/Load
    /// round-trips, multiplayer) and why those need PlayMode/manual verification instead.</summary>
    public class Stage13_0_RegressionTests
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

        private CarryableItem CreateCarryableItem(ItemDefinition definition = null)
        {
            GameObject go = Track(new GameObject("TestItem"));
            go.AddComponent<Rigidbody>();
            go.AddComponent<BoxCollider>();
            CarryableItem item = go.AddComponent<CarryableItem>();
            if (definition != null)
            {
                TestUtils.SetPrivateField(item, "definition", definition);
            }

            // CarryableItem caches its Rigidbody in Awake(); BeginAutomatedTransport (called
            // by ConveyorSegment.TryAccept on a successful hand-off) needs it set.
            TestUtils.InvokeAwake(item);
            return item;
        }

        private Shiftworks.Power.PowerManager CreatePowerManager(float capacityKw)
        {
            GameObject go = Track(new GameObject("TestPowerManager"));
            Shiftworks.Power.PowerManager manager = go.AddComponent<Shiftworks.Power.PowerManager>();
            TestUtils.SetPrivateField(manager, "initialCapacityKw", capacityKw);
            // RestoreUpgradeState(false) sets TotalCapacityKw = initialCapacityKw without
            // needing Awake() — see PowerManager.RestoreUpgradeState's own doc comment.
            manager.RestoreUpgradeState(false);
            return manager;
        }

        private EconomyManager CreateEconomyManager(int startingBalance)
        {
            GameObject go = Track(new GameObject("TestEconomy"));
            EconomyManager economy = go.AddComponent<EconomyManager>();
            economy.RestoreBalance(startingBalance);
            return economy;
        }

        // ---------------------------------------------------------------
        // Fabrika genişletme (FactoryExpansionManager)
        // ---------------------------------------------------------------

        [Test]
        public void FactoryExpansion_TryPurchase_DeductsCorrectAmountAndUnlocks()
        {
            EconomyManager economy = CreateEconomyManager(1000);
            GameObject managerGo = Track(new GameObject("TestExpansionManager"));
            FactoryExpansionManager manager = managerGo.AddComponent<FactoryExpansionManager>();
            TestUtils.SetPrivateField(manager, "economyManager", economy);

            FactoryExpansionDefinition definition = Track(ScriptableObject.CreateInstance<FactoryExpansionDefinition>());
            TestUtils.SetPrivateField(definition, "expansionName", "Test Alanı");
            TestUtils.SetPrivateField(definition, "price", 300);

            bool unlockedEventFired = false;
            manager.ExpansionUnlocked += _ => unlockedEventFired = true;

            bool success = manager.TryPurchase(definition);

            Assert.IsTrue(success);
            Assert.AreEqual(700, economy.Balance, "Maliyet doğru düşülmedi.");
            Assert.IsTrue(manager.IsUnlocked(definition), "Alan açılmadı.");
            Assert.IsTrue(unlockedEventFired, "ExpansionUnlocked olayı tetiklenmedi.");
        }

        [Test]
        public void FactoryExpansion_TryPurchase_FailsWithInsufficientBalance()
        {
            EconomyManager economy = CreateEconomyManager(100);
            GameObject managerGo = Track(new GameObject("TestExpansionManager"));
            FactoryExpansionManager manager = managerGo.AddComponent<FactoryExpansionManager>();
            TestUtils.SetPrivateField(manager, "economyManager", economy);

            FactoryExpansionDefinition definition = Track(ScriptableObject.CreateInstance<FactoryExpansionDefinition>());
            TestUtils.SetPrivateField(definition, "expansionName", "Test Alanı");
            TestUtils.SetPrivateField(definition, "price", 300);

            bool success = manager.TryPurchase(definition);

            Assert.IsFalse(success, "Yetersiz bakiyeyle satın alma başarılı olmamalı.");
            Assert.AreEqual(100, economy.Balance, "Başarısız satın alma bakiyeyi değiştirmemeli.");
            Assert.IsFalse(manager.IsUnlocked(definition));
        }

        [Test]
        public void FactoryExpansion_TryPurchase_CannotBuyTheSameExpansionTwice()
        {
            EconomyManager economy = CreateEconomyManager(1000);
            GameObject managerGo = Track(new GameObject("TestExpansionManager"));
            FactoryExpansionManager manager = managerGo.AddComponent<FactoryExpansionManager>();
            TestUtils.SetPrivateField(manager, "economyManager", economy);

            FactoryExpansionDefinition definition = Track(ScriptableObject.CreateInstance<FactoryExpansionDefinition>());
            TestUtils.SetPrivateField(definition, "expansionName", "Test Alanı");
            TestUtils.SetPrivateField(definition, "price", 300);

            bool first = manager.TryPurchase(definition);
            bool second = manager.TryPurchase(definition);

            Assert.IsTrue(first);
            Assert.IsFalse(second, "Aynı alan iki kez satın alınabildi — regresyon.");
            Assert.AreEqual(700, economy.Balance, "İkinci (reddedilen) deneme bakiyeyi tekrar düşürmemeli.");
        }

        // ---------------------------------------------------------------
        // Mevcut konveyör sistemi (ConveyorSegment)
        // ---------------------------------------------------------------

        [Test]
        public void Conveyor_TryAccept_AcceptsItemWhenEmptyAndPowered()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateCarryableItem();

            bool accepted = segment.TryAccept(item);

            Assert.IsTrue(accepted, "Boş, güç kısıtlaması olmayan bir segment ürünü kabul etmeli.");
            Assert.IsTrue(segment.IsOccupied);
        }

        [Test]
        public void Conveyor_TryAccept_RejectsWhenAlreadyOccupied_BackPressure()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem first = CreateCarryableItem();
            CarryableItem second = CreateCarryableItem();

            bool firstAccepted = segment.TryAccept(first);
            bool secondAccepted = segment.TryAccept(second);

            Assert.IsTrue(firstAccepted);
            Assert.IsFalse(secondAccepted, "Dolu segment ikinci ürünü kabul etti — back-pressure regresyonu.");
        }

        [Test]
        public void Conveyor_TryAccept_RejectsDuringPowerOutage()
        {
            Shiftworks.Power.PowerManager powerManager = CreatePowerManager(capacityKw: 0f);
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 1f);

            CarryableItem item = CreateCarryableItem();
            bool accepted = segment.TryAccept(item);

            Assert.IsFalse(accepted, "Kapasitesi 0 olan bir PowerManager varken segment yine de ürün kabul etti.");
            Assert.IsFalse(segment.IsOccupied);
        }

        [Test]
        public void Conveyor_TryAccept_SucceedsAfterPowerIsRestored()
        {
            // Same scenario as above, but with enough capacity — simulates "elektrik geri
            // geldiğinde üretimin devam etmesi" at the TryAccept-gating level (the real
            // continuous Update() resume behavior still needs a PlayMode/manual check, see
            // report).
            Shiftworks.Power.PowerManager powerManager = CreatePowerManager(capacityKw: 5f);
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            TestUtils.SetPrivateField(segment, "powerManager", powerManager);
            TestUtils.SetPrivateField(segment, "powerDemandKw", 1f);

            CarryableItem item = CreateCarryableItem();
            bool accepted = segment.TryAccept(item);

            Assert.IsTrue(accepted, "Yeterli güç kapasitesi varken segment ürünü kabul etmedi.");
        }

        [Test]
        public void Conveyor_DetectCycle_LogsWarningForCircularChain()
        {
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment b = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            TestUtils.SetPrivateField(a, "nextReceiverBehaviour", b);
            TestUtils.SetPrivateField(b, "nextReceiverBehaviour", a);

            // DetectCycle (called from Start(), which never runs without Play Mode) reads
            // the cached _nextReceiver field, which is only populated in Awake() — both are
            // invoked explicitly here since this specific test needs the real chain-walking
            // behavior, not just the serialized wiring.
            TestUtils.InvokeAwake(a);
            TestUtils.InvokeAwake(b);

            LogAssert.Expect(LogType.Warning, new Regex("Konveyör döngüsü tespit edildi"));
            TestUtils.InvokeMethod(a, "DetectCycle");
        }

        [Test]
        public void Conveyor_DetectCycle_DoesNotWarnForAStraightChain()
        {
            ConveyorSegment a = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            ConveyorSegment b = CreateSegment(Vector3.forward * 2f, Vector3.forward * 4f);
            TestUtils.SetPrivateField(a, "nextReceiverBehaviour", b);

            TestUtils.InvokeAwake(a);
            TestUtils.InvokeAwake(b);

            // No LogAssert.Expect — a stray warning here would fail the test via
            // LogAssert's own unhandled-message check at TearDown.
            TestUtils.InvokeMethod(a, "DetectCycle");
            LogAssert.NoUnexpectedReceived();
        }

        // ---------------------------------------------------------------
        // Mevcut makineler (MachineController) — gerçek proje reçetesiyle
        // ---------------------------------------------------------------

        [Test]
        public void MachineController_TryAcceptInput_AcceptsRealCutMetalRecipeInput()
        {
            RecipeDefinition recipe = AssetDatabase.LoadAssetAtPath<RecipeDefinition>(
                "Assets/_Project/Data/Recipes/CutMetalRecipe.asset");
            Assert.IsNotNull(recipe, "Gerçek proje reçetesi (CutMetalRecipe.asset) bulunamadı — veri yolu değişmiş olabilir.");
            Assert.IsNotNull(recipe.InputItem, "CutMetalRecipe'nin InputItem'ı atanmamış.");

            GameObject machineGo = Track(new GameObject("TestMachine"));
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();
            TestUtils.SetPrivateField(machine, "recipe", recipe);

            CarryableItem item = CreateCarryableItem(recipe.InputItem);

            // TryAcceptInput calls Destroy(carried.gameObject) on success — harmless in real
            // Play Mode, but the Editor logs an Error-level warning when Destroy() (not
            // DestroyImmediate) is called outside Play Mode, which is exactly this EditMode
            // test's context. This is a known, documented artifact of testing a Play-Mode-
            // oriented method from EditMode, not a real code defect — expected explicitly so
            // it doesn't fail the test via LogAssert's unhandled-message check.
            LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
            bool accepted = machine.TryAcceptInput(item);

            Assert.IsTrue(accepted, "Mevcut CutMetalRecipe'nin kendi girdi ürünü artık kabul edilmiyor — regresyon.");
        }

        [Test]
        public void MachineController_TryAcceptInput_RejectsWrongItemForRecipe()
        {
            RecipeDefinition recipe = AssetDatabase.LoadAssetAtPath<RecipeDefinition>(
                "Assets/_Project/Data/Recipes/CutMetalRecipe.asset");
            ItemDefinition wrongItem = AssetDatabase.LoadAssetAtPath<ItemDefinition>(
                "Assets/_Project/Data/Items/CutMetalPart.asset"); // the OUTPUT, not the input
            Assert.IsNotNull(recipe);
            Assert.IsNotNull(wrongItem);
            Assert.AreNotEqual(recipe.InputItem, wrongItem, "Test varsayımı geçersiz: çıktı ürünü girdiyle aynı.");

            GameObject machineGo = Track(new GameObject("TestMachine"));
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();
            TestUtils.SetPrivateField(machine, "recipe", recipe);

            CarryableItem item = CreateCarryableItem(wrongItem);
            bool accepted = machine.TryAcceptInput(item);

            Assert.IsFalse(accepted, "Makine reçeteyle uyuşmayan bir ürünü kabul etti.");
        }
    }
}
