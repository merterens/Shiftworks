using System.Collections.Generic;
using NUnit.Framework;
using Shiftworks.Items;
using Shiftworks.Multiplayer;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(13B hotfix regression) Covers the bug reported after 13B's manual playtest:
    /// a storage-withdrawn item's Rigidbody stayed permanently kinematic in a single-player
    /// scene (silently freezing it in place — the item never visually reached the player's
    /// hand even though CurrentHolder/StoredCount updated correctly) because NetworkRigidbody
    /// forces Rigidbody.isKinematic = true as its own safe default, and the only place that
    /// would normally correct it (OnNetworkSpawn) never runs without a NetworkManager. See
    /// NetworkCarryableItem.Awake()'s own doc comment for the full story.</summary>
    public class Stage13B_Hotfix_NetworkCarryableItemTests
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

        private GameObject BuildNetworkedItem()
        {
            GameObject go = Track(new GameObject("TestNetworkedItem"));
            go.AddComponent<BoxCollider>();
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true; // Reproduces NetworkRigidbody's own unhelpful Awake-time default.
            go.AddComponent<CarryableItem>();
            go.AddComponent<NetworkObject>();
            go.AddComponent<NetworkRigidbody>();
            go.AddComponent<NetworkTransform>();
            NetworkCarryableItem networkItem = go.AddComponent<NetworkCarryableItem>();
            TestUtils.SetPrivateField(networkItem, "carryableItem", go.GetComponent<CarryableItem>());
            return go;
        }

        [Test]
        public void Awake_WithNoNetworkManager_DisablesNetworkingAndRestoresDynamicPhysics()
        {
            Assert.IsNull(NetworkManager.Singleton,
                "This test assumes no NetworkManager exists in the EditMode test domain.");

            GameObject go = BuildNetworkedItem();
            NetworkCarryableItem networkItem = go.GetComponent<NetworkCarryableItem>();

            TestUtils.InvokeAwake(networkItem);

            Assert.IsFalse(go.GetComponent<NetworkRigidbody>().enabled,
                "NetworkRigidbody must be disabled with no NetworkManager, or it will permanently force the Rigidbody kinematic.");
            Assert.IsFalse(go.GetComponent<NetworkTransform>().enabled);
            Assert.IsFalse(go.GetComponent<Rigidbody>().isKinematic,
                "The Rigidbody must be restored to dynamic — this is the exact state a withdrawn storage item got stuck in.");
            Assert.IsFalse(networkItem.enabled,
                "NetworkCarryableItem itself has nothing to mirror without a NetworkManager.");
        }

        // (13B BUG-01 reoccurrence note) An Awake-ORDER race between this component and
        // NetworkRigidbody — not a logic bug in Awake() itself — is what let BUG-01 reoccur:
        // Unity does not guarantee Awake() order between sibling components, and that order
        // silently flipped after an unrelated recompile. [DefaultExecutionOrder] on
        // NetworkCarryableItem now forces it to run after NetworkRigidbody. This specific race
        // cannot be exercised reliably in an EditMode test: Object.Instantiate() of a
        // NetworkBehaviour-bearing prefab was confirmed, empirically, to dispatch Awake()
        // inconsistently in Edit Mode (differently between plain editor script execution and
        // the NUnit EditMode test runner, and differently again from real Play Mode). Real Play
        // Mode is the only environment that matches actual gameplay, and the fix was verified
        // there directly: scene-baked MetalSheet_1..5 and a freshly OutputStorage-withdrawn
        // CutMetalPart both came up non-kinematic, and holding one for 20 real physics frames
        // produced zero "Setting linear velocity of a kinematic body" warnings (previously
        // dozens per hold, from CarryableItem.cs:196).
    }
}
