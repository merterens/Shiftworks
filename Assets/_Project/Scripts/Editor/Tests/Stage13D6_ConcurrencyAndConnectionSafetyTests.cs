using System.Reflection;
using NUnit.Framework;
using Shiftworks.Conveyors;
using Shiftworks.Multiplayer;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13D.6, "atomik işlemler ve bağlantı güvenliği") Covers the pure,
    /// NetworkObject/NetworkManager-free pieces this stage introduces: ConveyorSegment's new
    /// IsClaimedForRemoval/ClaimForRemoval removal-race guard, and
    /// NetworkConveyorBuildBridge's private nested IdempotencyCache&lt;TResult&gt;.Purge (reached
    /// here via reflection on the cache instance's own runtime type, since the enclosing class
    /// is private — the same technique used live via MCP this stage to verify
    /// HandleClientDisconnected/PurgeClientState end to end).
    ///
    /// Deliberately does NOT attempt to unit-test ExecuteBuildOnServerCore/
    /// ExecuteRemoveOnServerCore/ExecuteReverseOnServerCore/ExecutePlaceOnConveyorOnServerCore
    /// themselves, or HandleClientDisconnected/PurgeClientState end to end, or the build-rollback
    /// try/catch — those need a real NetworkManager/NetworkObject/ConveyorShopTerminal/
    /// EconomyManager scene graph and were instead verified live via real MCP Play Mode this
    /// stage (see docs/STAGE_13D_TECHNICAL_PLAN.md EK-21 for the full live-test record and its
    /// honestly-reported limits).</summary>
    public class Stage13D6_ConcurrencyAndConnectionSafetyTests
    {
        // --- ConveyorSegment.IsClaimedForRemoval / ClaimForRemoval ---

        private ConveyorSegment CreateBareSegment()
        {
            var go = new GameObject("TestSegment");
            return go.AddComponent<ConveyorSegment>();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var segment in Object.FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(segment.gameObject);
            }
        }

        [Test]
        public void IsClaimedForRemoval_DefaultsToFalse()
        {
            ConveyorSegment segment = CreateBareSegment();
            Assert.IsFalse(segment.IsClaimedForRemoval);
        }

        [Test]
        public void ClaimForRemoval_SetsFlagToTrue()
        {
            ConveyorSegment segment = CreateBareSegment();
            segment.ClaimForRemoval();
            Assert.IsTrue(segment.IsClaimedForRemoval);
        }

        [Test]
        public void ClaimForRemoval_CalledTwice_StaysTrue_NeverThrows()
        {
            // Mirrors how a caller would behave if it (incorrectly) claimed the same segment from
            // two different resolve passes — the flag itself has no "already claimed" rejection
            // of its own; that responsibility belongs to the caller's own IsClaimedForRemoval
            // check made BEFORE calling this, exactly as ExecuteRemoveOnServerCore/
            // ExecuteReverseOnServerCore/ExecutePlaceOnConveyorOnServerCore now all do.
            ConveyorSegment segment = CreateBareSegment();
            segment.ClaimForRemoval();
            Assert.DoesNotThrow(() => segment.ClaimForRemoval());
            Assert.IsTrue(segment.IsClaimedForRemoval);
        }

        [Test]
        public void DifferentSegmentInstances_ClaimingOneDoesNotAffectTheOther()
        {
            ConveyorSegment claimed = CreateBareSegment();
            ConveyorSegment untouched = CreateBareSegment();
            claimed.ClaimForRemoval();
            Assert.IsTrue(claimed.IsClaimedForRemoval);
            Assert.IsFalse(untouched.IsClaimedForRemoval);
        }

        // --- NetworkConveyorBuildBridge.IdempotencyCache<TResult>.Purge ---

        private NetworkConveyorBuildBridge CreateBridge()
        {
            var go = new GameObject("TestBridge");
            return go.AddComponent<NetworkConveyorBuildBridge>();
        }

        [TearDown]
        public void TearDownBridges()
        {
            foreach (var bridge in Object.FindObjectsByType<NetworkConveyorBuildBridge>(FindObjectsSortMode.None))
            {
                Object.DestroyImmediate(bridge.gameObject);
            }
        }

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
        public void IdempotencyCache_Purge_RemovesStoredEntryForThatClient()
        {
            NetworkConveyorBuildBridge bridge = CreateBridge();
            object cache = GetBuildCache(bridge);
            System.Type cacheType = cache.GetType();
            MethodInfo store = cacheType.GetMethod("Store");
            MethodInfo tryGet = cacheType.GetMethod("TryGet");
            MethodInfo purge = cacheType.GetMethod("Purge");

            object result = MakeBuildResult(true, "ok");
            store.Invoke(cache, new object[] { 42UL, 7, result });

            object[] beforeArgs = { 42UL, 7, null };
            bool foundBefore = (bool)tryGet.Invoke(cache, beforeArgs);
            Assert.IsTrue(foundBefore, "Precondition: the entry must exist before purging.");

            purge.Invoke(cache, new object[] { 42UL });

            object[] afterArgs = { 42UL, 7, null };
            bool foundAfter = (bool)tryGet.Invoke(cache, afterArgs);
            Assert.IsFalse(foundAfter, "Purge(clientId) must remove every entry stored for that client.");
        }

        [Test]
        public void IdempotencyCache_Purge_DoesNotAffectOtherClients()
        {
            NetworkConveyorBuildBridge bridge = CreateBridge();
            object cache = GetBuildCache(bridge);
            System.Type cacheType = cache.GetType();
            MethodInfo store = cacheType.GetMethod("Store");
            MethodInfo tryGet = cacheType.GetMethod("TryGet");
            MethodInfo purge = cacheType.GetMethod("Purge");

            store.Invoke(cache, new object[] { 1UL, 10, MakeBuildResult(true, "a") });
            store.Invoke(cache, new object[] { 2UL, 10, MakeBuildResult(true, "b") });

            purge.Invoke(cache, new object[] { 1UL });

            object[] clientOneArgs = { 1UL, 10, null };
            object[] clientTwoArgs = { 2UL, 10, null };
            bool foundOne = (bool)tryGet.Invoke(cache, clientOneArgs);
            bool foundTwo = (bool)tryGet.Invoke(cache, clientTwoArgs);

            Assert.IsFalse(foundOne, "The purged client's entry must be gone.");
            Assert.IsTrue(foundTwo, "A different client's entry must be untouched.");
        }

        [Test]
        public void IdempotencyCache_Purge_UnknownClient_NeverThrows()
        {
            NetworkConveyorBuildBridge bridge = CreateBridge();
            object cache = GetBuildCache(bridge);
            MethodInfo purge = cache.GetType().GetMethod("Purge");
            Assert.DoesNotThrow(() => purge.Invoke(cache, new object[] { 999UL }));
        }
    }
}
