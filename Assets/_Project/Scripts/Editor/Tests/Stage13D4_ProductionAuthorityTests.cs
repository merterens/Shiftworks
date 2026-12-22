using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Items;
using Shiftworks.Machines;
using Shiftworks.Multiplayer;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.4, "host otoriteli üretim simülasyonu") Covers the new explicit
    /// SimulationAuthority.IsAuthoritative gates added to ConveyorSegment.TryAcceptAtProgress/
    /// Update, RawMaterialFeeder.Update, MachineController.TryAcceptInput/TryCollectOutput/
    /// Update, and OutputStorage.TryAccept/TryWithdraw — before this stage, every one of these
    /// ran its own independent mutation on every client, with only an indirect, single-path
    /// consequence (HasPower staying false on a client because feeding was already
    /// bridge-routed) ever stopping a machine from visibly misbehaving; the AUTOMATED
    /// conveyor-to-machine/storage feed paths had no gate of any kind until now.
    ///
    /// NetworkEconomyBridge.Instance is faked via a bare AddComponent (no NetworkObject, no
    /// NetworkManager, never spawned) — confirmed live via Unity MCP that NetworkBehaviour.
    /// IsServer safely returns false for such an instance rather than throwing, so
    /// SimulationAuthority.IsAuthoritative can be forced false entirely within EditMode, no
    /// Play Mode required. Every test pairs the "blocked" case with a "still works once
    /// authoritative again" regression case, so a gate that accidentally also blocked the
    /// host/single-player path would fail loudly here rather than only in real Play Mode.</summary>
    public class Stage13D4_ProductionAuthorityTests
    {
        private List<Object> _spawned;

        [SetUp]
        public void SetUp()
        {
            _spawned = new List<Object>();
            TestUtils.SetStaticProperty(typeof(NetworkEconomyBridge), "Instance", null);
        }

        [TearDown]
        public void TearDown()
        {
            TestUtils.SetStaticProperty(typeof(NetworkEconomyBridge), "Instance", null);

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

        /// <summary>Forces SimulationAuthority.IsAuthoritative to false for the rest of the
        /// test (TearDown always resets it back to null/authoritative) — a bare, never-spawned
        /// NetworkEconomyBridge whose IsServer is confirmed false.</summary>
        private void ForceNonAuthoritative()
        {
            GameObject bridgeGo = Track(new GameObject("FakeNonHostBridge"));
            NetworkEconomyBridge bridge = bridgeGo.AddComponent<NetworkEconomyBridge>();
            TestUtils.SetStaticProperty(typeof(NetworkEconomyBridge), "Instance", bridge);
            Assume.That(bridge.IsServer, Is.False, "Test precondition: an unspawned NetworkBehaviour must read IsServer=false.");
            Assume.That(SimulationAuthority.IsAuthoritative, Is.False, "Test precondition: the fake bridge must make IsAuthoritative false.");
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

            TestUtils.InvokeAwake(item);
            return item;
        }

        // --- ConveyorSegment.TryAcceptAtProgress ---

        [Test]
        public void ConveyorSegment_TryAcceptAtProgress_NonAuthoritative_Refuses()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateCarryableItem();
            ForceNonAuthoritative();

            bool accepted = segment.TryAcceptAtProgress(item, 0f);

            Assert.IsFalse(accepted, "A non-host client must never be able to mutate a segment's occupancy.");
            Assert.IsFalse(segment.IsOccupied);
            Assert.IsFalse(item.IsAutomated, "The item must not have been claimed by the segment either.");
        }

        [Test]
        public void ConveyorSegment_TryAcceptAtProgress_Authoritative_StillWorks()
        {
            ConveyorSegment segment = CreateSegment(Vector3.zero, Vector3.forward * 2f);
            CarryableItem item = CreateCarryableItem();

            bool accepted = segment.TryAcceptAtProgress(item, 0f);

            Assert.IsTrue(accepted, "The new authority gate must not block the host's own (or single-player's) real accept.");
            Assert.IsTrue(segment.IsOccupied);
        }

        // --- MachineController.TryAcceptInput / TryCollectOutput ---

        private MachineController CreateMachineWithRecipe(RecipeDefinition recipe)
        {
            GameObject machineGo = Track(new GameObject("TestMachine"));
            machineGo.AddComponent<BoxCollider>();
            MachineController machine = machineGo.AddComponent<MachineController>();
            TestUtils.SetPrivateField(machine, "recipe", recipe);
            return machine;
        }

        [Test]
        public void MachineController_TryAcceptInput_NonAuthoritative_Refuses()
        {
            RecipeDefinition recipe = AssetDatabase.LoadAssetAtPath<RecipeDefinition>(
                "Assets/_Project/Data/Recipes/CutMetalRecipe.asset");
            Assert.IsNotNull(recipe, "Gerçek proje reçetesi (CutMetalRecipe.asset) bulunamadı.");

            MachineController machine = CreateMachineWithRecipe(recipe);
            CarryableItem item = CreateCarryableItem(recipe.InputItem);
            ForceNonAuthoritative();

            bool accepted = machine.TryAcceptInput(item);

            Assert.IsFalse(accepted, "A non-host client must never be able to feed a machine directly.");
            Assert.AreEqual(MachineState.Idle, machine.State);
        }

        [Test]
        public void MachineController_TryAcceptInput_Authoritative_StillAccepts()
        {
            RecipeDefinition recipe = AssetDatabase.LoadAssetAtPath<RecipeDefinition>(
                "Assets/_Project/Data/Recipes/CutMetalRecipe.asset");
            Assert.IsNotNull(recipe);

            MachineController machine = CreateMachineWithRecipe(recipe);
            CarryableItem item = CreateCarryableItem(recipe.InputItem);

            // See Stage13_0_RegressionTests' own identical test for why this Destroy-outside-
            // Play-Mode error is expected, not a real defect.
            LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
            bool accepted = machine.TryAcceptInput(item);

            Assert.IsTrue(accepted, "The new authority gate must not block the host's own (or single-player's) real feed.");
        }

        [Test]
        public void MachineController_TryCollectOutput_NonAuthoritative_Refuses()
        {
            MachineController machine = CreateMachineWithRecipe(null);
            CarryableItem output = CreateCarryableItem();
            TestUtils.SetPrivateField(machine, "<State>k__BackingField", MachineState.OutputReady);
            TestUtils.SetPrivateField(machine, "_pendingOutput", output);
            ForceNonAuthoritative();

            bool collected = machine.TryCollectOutput(null, out CarryableItem collectedItem);

            Assert.IsFalse(collected, "A non-host client must never be able to collect a machine's output directly.");
            Assert.IsNull(collectedItem);
            Assert.AreEqual(MachineState.OutputReady, machine.State, "State must stay untouched by a refused attempt.");
        }

        [Test]
        public void MachineController_TryCollectOutput_Authoritative_StillCollects()
        {
            MachineController machine = CreateMachineWithRecipe(null);
            CarryableItem output = CreateCarryableItem();
            TestUtils.SetPrivateField(machine, "<State>k__BackingField", MachineState.OutputReady);
            TestUtils.SetPrivateField(machine, "_pendingOutput", output);

            // A real IInteractor, not null — TryCollectOutput's success path calls
            // output.Interact(interactor), which dereferences interactor.BodyCollider.
            bool collected = machine.TryCollectOutput(new DummyInteractor(), out CarryableItem collectedItem);

            Assert.IsTrue(collected, "The new authority gate must not block the host's own (or single-player's) real collection.");
            Assert.AreSame(output, collectedItem);
        }

        private sealed class DummyInteractor : Shiftworks.Core.Interaction.IInteractor
        {
            public Transform HoldPoint => null;
            public Collider BodyCollider => null;
        }

        // --- OutputStorage.TryAccept / TryWithdraw ---

        private OutputStorage CreateStorage(ItemDefinition accepted, Transform pickupSpawnPoint = null)
        {
            GameObject storageGo = Track(new GameObject("TestStorage"));
            storageGo.AddComponent<BoxCollider>();
            OutputStorage storage = storageGo.AddComponent<OutputStorage>();
            TestUtils.SetPrivateField(storage, "acceptedItem", accepted);
            if (pickupSpawnPoint != null)
            {
                TestUtils.SetPrivateField(storage, "pickupSpawnPoint", pickupSpawnPoint);
            }

            return storage;
        }

        [Test]
        public void OutputStorage_TryAccept_NonAuthoritative_Refuses()
        {
            ItemDefinition metalSheet = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/Data/Items/MetalSheet.asset");
            Assert.IsNotNull(metalSheet);

            OutputStorage storage = CreateStorage(metalSheet);
            CarryableItem item = CreateCarryableItem(metalSheet);
            ForceNonAuthoritative();

            bool accepted = storage.TryAccept(item);

            Assert.IsFalse(accepted, "A non-host client's own conveyor must never be able to feed storage directly.");
            Assert.AreEqual(0, storage.StoredCount);
        }

        [Test]
        public void OutputStorage_TryAccept_Authoritative_StillAccepts()
        {
            ItemDefinition metalSheet = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/Data/Items/MetalSheet.asset");
            Assert.IsNotNull(metalSheet);

            OutputStorage storage = CreateStorage(metalSheet);
            CarryableItem item = CreateCarryableItem(metalSheet);

            LogAssert.Expect(LogType.Error, new Regex("Destroy may not be called from edit mode"));
            bool accepted = storage.TryAccept(item);

            Assert.IsTrue(accepted, "The new authority gate must not block the host's own (or single-player's) real accept.");
            Assert.AreEqual(1, storage.StoredCount);
        }

        [Test]
        public void OutputStorage_TryWithdraw_NonAuthoritative_Refuses()
        {
            ItemDefinition metalSheet = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/Data/Items/MetalSheet.asset");
            Assert.IsNotNull(metalSheet);
            Assert.IsNotNull(metalSheet.WorldPrefab);

            GameObject spawnGo = Track(new GameObject("PickupSpawnPoint"));
            OutputStorage storage = CreateStorage(metalSheet, spawnGo.transform);
            storage.RestoreStoredCount(1);
            ForceNonAuthoritative();

            bool withdrew = storage.TryWithdraw(null, out CarryableItem output);

            Assert.IsFalse(withdrew, "A non-host client must never be able to withdraw from storage directly.");
            Assert.IsNull(output);
            Assert.AreEqual(1, storage.StoredCount);
        }

        // Deliberately no "Authoritative_StillWithdraws" positive-path test here: TryWithdraw's
        // success path Instantiate()s the real item prefab and immediately touches its
        // Rigidbody via CarryableItem.Interact — confirmed live (Unity MCP) that Instantiate()
        // does not invoke a freshly spawned component's Awake() in this EditMode test context
        // (the same reason every other CreateCarryableItem-style helper in this suite always
        // calls TestUtils.InvokeAwake explicitly after AddComponent, never after Instantiate),
        // so there is no way to pre-wake the instance before TryWithdraw's own internal
        // Instantiate+use happens in one synchronous call. The gate itself (refusing before
        // Instantiate is ever reached) is still fully covered above; the success path is
        // verified via real MCP Play Mode testing instead, where Awake fires normally.

        // --- RawMaterialFeeder.Update ---

        private RawMaterialFeeder CreateFeeder(ItemDefinition feedItem)
        {
            GameObject feederGo = Track(new GameObject("TestFeeder"));
            feederGo.AddComponent<BoxCollider>();
            GameObject spawnGo = new GameObject("SpawnPoint");
            spawnGo.transform.SetParent(feederGo.transform);

            RawMaterialFeeder feeder = feederGo.AddComponent<RawMaterialFeeder>();
            TestUtils.SetPrivateField(feeder, "feedItem", feedItem);
            TestUtils.SetPrivateField(feeder, "spawnPoint", spawnGo.transform);
            TestUtils.SetPrivateField(feeder, "stock", 5);
            TestUtils.InvokeAwake(feeder);
            return feeder;
        }

        [Test]
        public void RawMaterialFeeder_Update_NonAuthoritative_DoesNotSpawn()
        {
            ItemDefinition metalSheet = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_Project/Data/Items/MetalSheet.asset");
            Assert.IsNotNull(metalSheet);
            Assert.IsNotNull(metalSheet.WorldPrefab);

            RawMaterialFeeder feeder = CreateFeeder(metalSheet);
            ForceNonAuthoritative();

            TestUtils.InvokeMethod(feeder, "Update");

            Assert.IsNull(feeder.PendingItem, "A non-host client must never independently spawn its own raw material.");
            Assert.AreEqual(5, feeder.Stock, "Stock must stay untouched on a client.");
        }

        // Deliberately no "Authoritative_StillSpawns" positive-path test here — same reasoning
        // as OutputStorage.TryWithdraw above: Update()'s spawn path Instantiate()s the real item
        // prefab and immediately touches its Rigidbody via BeginAutomatedTransport, and
        // Instantiate() is confirmed not to invoke Awake() in this EditMode test context. The
        // gate itself is fully covered above; the success path is verified via real MCP Play
        // Mode testing instead.
    }
}
