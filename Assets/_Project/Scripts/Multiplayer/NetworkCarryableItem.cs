using Shiftworks.Items;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 11C-1) One-way host -> everyone mirror of a single CarryableItem's
    /// held/automated state, so a non-host client's own "E - Al" prompt correctly disables
    /// for an item someone else (host or another client) already holds or an automated
    /// line already owns. CarryableItem itself is NOT a NetworkBehaviour (stays a plain
    /// MonoBehaviour so it keeps working completely unchanged in single-player, with zero
    /// NetworkObject/NetworkManager dependency) — this is a thin sibling component instead,
    /// same relationship NetworkEconomyBridge has to EconomyManager/MachinePurchaseManager.
    ///
    /// The item's actual Transform/physics sync is NetworkTransform + NetworkRigidbody's job
    /// (added alongside this on the same GameObject by the editor tool); this component only
    /// ever touches the one boolean CarryableItem.CanInteract needs, plus mirroring the same
    /// "Ignore Raycast" layer toggle CarryableItem.Interact/Drop already do locally (see
    /// ApplyUnavailable) — needed because that method only actually executes on the host now,
    /// so without this a client's own held item would stay on its normal layer on THEIR
    /// screen and block their own forward interaction raycast. Pickup/drop/throw REQUESTS
    /// are NetworkItemInteractionBridge's job, not this component's.
    ///
    /// (13B hotfix v2) [DefaultExecutionOrder] is load-bearing, not cosmetic: Awake()'s own
    /// no-NetworkManager guard (below) only works if it runs AFTER NetworkRigidbody.Awake()
    /// has already forced Rigidbody.isKinematic = true (NetworkRigidbody.Initialize, called
    /// from its own Awake() — confirmed by reading the installed com.unity.netcode.
    /// gameobjects package source, not assumed). Unity does NOT guarantee Awake() order
    /// between sibling components on the same GameObject beyond the order they happen to be
    /// listed in — in practice this can silently flip after ANY recompile/domain reload, with
    /// no code change to this file at all. A hard, explicit, very-late execution order is the
    /// only way to make this correction order-independent instead of lucky. (This is exactly
    /// what broke after Stage 13B's conveyor hotfix recompiled the project: the item-pickup
    /// lockup this fixes was reported again afterward even though nothing in this file had
    /// changed since it was first verified working.)
    /// </summary>
    [DefaultExecutionOrder(1000)]
    public class NetworkCarryableItem : NetworkBehaviour
    {
        [SerializeField] private CarryableItem carryableItem;

        private readonly NetworkVariable<bool> _syncedUnavailable = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        // (Stage 11C-1) CarryableItem.Interact/Drop also move the GameObject onto/off the
        // "Ignore Raycast" layer so the HOLDER's own forward-raycast (the held item sits
        // exactly on that axis) doesn't hit the item it is itself carrying — but that method
        // now only ever actually runs on the host. Without mirroring the layer here too, a
        // client's OWN held item would stay on its normal layer on that client's own screen
        // and block their own interaction raycast the moment they picked anything up.
        // Captured once at spawn so it is restored correctly regardless of which non-Default
        // layer a particular item prefab might use.
        private int _originalLayer;
        private bool _originalLayerCaptured;

        /// <summary>(13B hotfix) Item prefabs carry NetworkObject/NetworkTransform/
        /// NetworkRigidbody/NetworkCarryableItem so the SAME prefab works unchanged in both
        /// single-player and multiplayer scenes (no copy, per this project's "var olan mantık
        /// kopyalanmaz" rule) — but NetworkRigidbody forces Rigidbody.isKinematic = true as
        /// its own safe default until OnNetworkSpawn tells it otherwise. A single-player scene
        /// has no NetworkManager at all, so this NetworkObject is never spawned and
        /// OnNetworkSpawn never runs — NetworkRigidbody's default stuck forever, silently
        /// freezing any freshly-instantiated item (e.g. OutputStorage.TryWithdraw's spawned
        /// instance) in place even though CarryableItem's own CurrentHolder/layer logic
        /// completed correctly. Disabling the networking components entirely (and undoing
        /// their one-time Awake-time side effect) the moment we can prove no multiplayer
        /// session will ever exist in this process restores single-player's original,
        /// always-dynamic physics — a real multiplayer scene always has NetworkManager.
        /// Singleton by the time any item is instantiated during actual play, so this guard
        /// never fires there and every Network* component behaves exactly as before.</summary>
        private void Awake()
        {
            if (NetworkManager.Singleton != null)
            {
                return;
            }

            NetworkRigidbody networkRigidbody = GetComponent<NetworkRigidbody>();
            if (networkRigidbody != null)
            {
                networkRigidbody.enabled = false;
            }

            NetworkTransform networkTransform = GetComponent<NetworkTransform>();
            if (networkTransform != null)
            {
                networkTransform.enabled = false;
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
            }

            enabled = false;
        }

        public override void OnNetworkSpawn()
        {
            if (carryableItem == null)
            {
                carryableItem = GetComponent<CarryableItem>();
            }

            if (!_originalLayerCaptured)
            {
                _originalLayer = gameObject.layer;
                _originalLayerCaptured = true;
            }

            _syncedUnavailable.OnValueChanged += HandleUnavailableChanged;

            if (IsServer)
            {
                _syncedUnavailable.Value = ComputeUnavailable();
            }
            else
            {
                ApplyUnavailable(_syncedUnavailable.Value);
            }
        }

        public override void OnNetworkDespawn()
        {
            _syncedUnavailable.OnValueChanged -= HandleUnavailableChanged;
        }

        private void Update()
        {
            if (!IsServer || carryableItem == null)
            {
                return;
            }

            bool unavailable = ComputeUnavailable();
            if (unavailable != _syncedUnavailable.Value)
            {
                _syncedUnavailable.Value = unavailable;
            }
        }

        private bool ComputeUnavailable() => carryableItem.IsHeld || carryableItem.IsAutomated;

        private void HandleUnavailableChanged(bool previousValue, bool newValue)
        {
            if (IsServer)
            {
                return;
            }

            ApplyUnavailable(newValue);
        }

        private void ApplyUnavailable(bool unavailable)
        {
            if (carryableItem != null)
            {
                carryableItem.SetNetworkAvailability(!unavailable);
            }

            gameObject.layer = unavailable ? LayerMask.NameToLayer("Ignore Raycast") : _originalLayer;
        }
    }
}
