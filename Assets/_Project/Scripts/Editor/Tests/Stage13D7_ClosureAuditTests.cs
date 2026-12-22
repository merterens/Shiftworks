using System.Reflection;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Multiplayer;
using Shiftworks.Player;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.7, "genel entegrasyon ve teknik kapanış") Locks in automated EditMode
    /// coverage for the three pieces of new production code this stage adds (verified live via
    /// real MCP Play Mode fault injection first, see docs/STAGE_13D_TECHNICAL_PLAN.md EK-22):
    /// ConveyorPlacementController.PlaceModule's new defensive null-check on a prefab missing a
    /// ConveyorSegment component, BuildChain's new per-tile rollback try/catch, and
    /// NetworkConveyorBuildBridge's IdempotencyCache&lt;TResult&gt; per-client capacity bound
    /// (CapacityPerClient=64) for a single long-connected client — previously only covered for
    /// Purge (Stage 13D.6), never for the cap itself. Deliberately does NOT attempt to unit-test
    /// ExecuteBuildOnServerCore's own extended NetworkObject-cleanup branch (needs a real
    /// NetworkManager/NetworkObject spawn-or-not state), verified live instead.</summary>
    public class Stage13D7_ClosureAuditTests
    {
        [TearDown]
        public void TearDown()
        {
            foreach (var segment in Object.FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(segment.gameObject);
            }

            foreach (var bridge in Object.FindObjectsByType<NetworkConveyorBuildBridge>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(bridge.gameObject);
            }
        }

        // --- IdempotencyCache<TResult> per-client capacity bound ---

        private static object GetBuildCache(NetworkConveyorBuildBridge bridge)
        {
            FieldInfo field = typeof(NetworkConveyorBuildBridge).GetField(
                "_buildCache", BindingFlags.NonPublic | BindingFlags.Instance);
            return field.GetValue(bridge);
        }

        private static object MakeBuildResult(bool success, string reason)
        {
            System.Type resultType = typeof(NetworkConveyorBuildBridge).GetNestedType(
                "BuildResult", BindingFlags.NonPublic);
            return System.Activator.CreateInstance(resultType, new object[] { success, reason });
        }

        [Test]
        public void IdempotencyCache_SingleLongConnectedClient_NeverGrowsPastCapacity()
        {
            var go = new GameObject("TestBridge13D7");
            NetworkConveyorBuildBridge bridge = go.AddComponent<NetworkConveyorBuildBridge>();
            object cache = GetBuildCache(bridge);
            System.Type cacheType = cache.GetType();
            MethodInfo store = cacheType.GetMethod("Store");
            MethodInfo tryGet = cacheType.GetMethod("TryGet");

            const ulong clientId = 555001UL;
            const int capacityPerClient = 64;
            const int totalStored = 100;

            for (int i = 0; i < totalStored; i++)
            {
                store.Invoke(cache, new object[] { clientId, i, MakeBuildResult(true, "ok" + i) });
            }

            int evictedCount = totalStored - capacityPerClient;
            for (int i = 0; i < evictedCount; i++)
            {
                object[] args = { clientId, i, null };
                bool found = (bool)tryGet.Invoke(cache, args);
                Assert.IsFalse(found, $"reqId {i} should have been evicted (oldest-first) once capacity was exceeded.");
            }

            for (int i = evictedCount; i < totalStored; i++)
            {
                object[] args = { clientId, i, null };
                bool found = (bool)tryGet.Invoke(cache, args);
                Assert.IsTrue(found, $"reqId {i} is within the most recent {capacityPerClient} entries and must still be cached.");
            }
        }

        // --- ConveyorPlacementController.PlaceModule: defensive null-check on a prefab missing
        // a ConveyorSegment component (closes the gap where ConveyorDefinition.IsValid only
        // checks modulePrefab != null, never its component makeup) ---

        [Test]
        public void PlaceModule_PrefabMissingConveyorSegment_ThrowsAndDestroysInstance()
        {
            var brokenPrefabGo = new GameObject("BrokenModulePrefab_NoSegment");

            var definition = ScriptableObject.CreateInstance<ConveyorDefinition>();
            SerializedObjectSetPrefab(definition, brokenPrefabGo);

            var tile = new ConveyorCurveTile(Vector3.zero, new Vector3(0f, 0f, 2f));

            // PlaceModule's new cleanup path calls the real, Play-Mode-oriented Object.Destroy
            // (correct for actual gameplay, never literally invoked in edit mode) — Unity logs
            // an edit-mode warning for that call, which this test explicitly expects rather
            // than letting it fail the test as an unhandled log message.
            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("Destroy may not be called from edit mode"));

            Assert.Throws<System.InvalidOperationException>(() =>
                ConveyorPlacementController.PlaceModule(definition, tile, "test-line", 10));

            Object.DestroyImmediate(brokenPrefabGo);
            Object.DestroyImmediate(definition);
        }

        private static void SerializedObjectSetPrefab(ConveyorDefinition definition, GameObject prefab)
        {
            // Plain reflection on the in-memory ScriptableObject instance (never an asset on
            // disk here), so the asset/scene serialization boundary that silently nulls a
            // scene-object reference assigned to a persisted ASSET's field (discovered live
            // this stage) does not apply — this instance is never saved to disk.
            FieldInfo field = typeof(ConveyorDefinition).GetField(
                "modulePrefab", BindingFlags.NonPublic | BindingFlags.Instance);
            field.SetValue(definition, prefab);
        }

        // --- BuildChain: per-tile rollback when a later tile throws partway through a
        // multi-tile chain ---

        [Test]
        public void BuildChain_TileFailure_RethrowsWithoutSwallowingOrThrowingOnEmptyRollback()
        {
            // A prefab with no ConveyorSegment makes every tile fail identically (PlaceModule's
            // own check), so tile 0 itself throws before BuildChain's `created` list ever gains
            // an entry — this exercises BuildChain's try/catch wrapper's own correctness (its
            // rollback destroy-loop must run cleanly over an EMPTY list and still rethrow,
            // instead of swallowing the exception or throwing a secondary one) rather than the
            // non-empty-rollback-list case, which was instead reasoned through via code review
            // (see docs/STAGE_13D_TECHNICAL_PLAN.md EK-22: BuildChain only ever touches existing
            // equipment's wiring AFTER every tile is confirmed created, so a non-empty rollback
            // never needs to un-wire anything external) and is structurally identical (same
            // foreach+Destroy loop) to the single-item PlaceModule rollback this file and the
            // live MCP fault-injection test both already exercise directly.
            var brokenPrefabGo = new GameObject("BrokenModulePrefab_ChainTest");
            var definition = ScriptableObject.CreateInstance<ConveyorDefinition>();
            SerializedObjectSetPrefab(definition, brokenPrefabGo);

            var tiles = new System.Collections.Generic.List<ConveyorCurveTile>
            {
                new ConveyorCurveTile(Vector3.zero, new Vector3(0f, 0f, 2f)),
                new ConveyorCurveTile(new Vector3(0f, 0f, 2f), new Vector3(0f, 0f, 4f)),
            };

            UnityEngine.TestTools.LogAssert.Expect(LogType.Error,
                new System.Text.RegularExpressions.Regex("Destroy may not be called from edit mode"));

            Assert.Throws<System.InvalidOperationException>(() =>
                ConveyorPlacementController.BuildChain(definition, tiles, 20, null, null, out string lineId));

            Object.DestroyImmediate(brokenPrefabGo);
            Object.DestroyImmediate(definition);
        }
    }
}
