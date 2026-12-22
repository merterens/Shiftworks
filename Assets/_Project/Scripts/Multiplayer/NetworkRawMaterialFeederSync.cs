using Shiftworks.Conveyors;
using Shiftworks.Items;
using Unity.Netcode;
using UnityEngine;

namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 13D.4) The feeder-side twin of NetworkMachineController's SpawnPendingOutputIfNeeded
    /// — RawMaterialFeeder itself is untouched (still a plain MonoBehaviour, still only ever
    /// instantiates via Instantiate()); this thin sibling component watches the host's own
    /// feeder for a freshly created PendingItem and NetworkObject.Spawn's it exactly once, the
    /// same "every item that becomes real must be host-spawned" rule machine output and storage
    /// withdrawal already follow. Before this, a raw material was NEVER networked at all — each
    /// client's own (now-gated, inert) RawMaterialFeeder.Update() used to instantiate its own
    /// independent, invisible-to-others copy.
    ///
    /// Deliberately does not mirror Stock as a NetworkVariable — nothing in the UI reads a
    /// feeder's stock on a remote client today (InteractionPrompt is host-only, feeders aren't
    /// player-interactable beyond the always-true CanInteract stub), so there is nothing to
    /// desync; this stays a pure net-new addition, not a refactor of existing sync.
    /// </summary>
    public class NetworkRawMaterialFeederSync : NetworkBehaviour
    {
        [SerializeField] private RawMaterialFeeder feeder;

        private CarryableItem _lastSpawnedPendingItem;

        public override void OnNetworkSpawn()
        {
            if (feeder == null)
            {
                feeder = GetComponent<RawMaterialFeeder>();
            }
        }

        private void Update()
        {
            if (!IsServer || feeder == null)
            {
                return;
            }

            CarryableItem pending = feeder.PendingItem;
            if (pending == null || ReferenceEquals(pending, _lastSpawnedPendingItem))
            {
                return;
            }

            _lastSpawnedPendingItem = pending;

            NetworkObject itemNetworkObject = pending.GetComponent<NetworkObject>();
            if (itemNetworkObject == null)
            {
                Debug.LogWarning($"[Shiftworks][MP] '{pending.name}' ham madde prefab'ında NetworkObject yok — " +
                    "sadece host'ta görünecek, diğer istemcilere yayılmayacak.");
                return;
            }

            if (!itemNetworkObject.IsSpawned)
            {
                itemNetworkObject.Spawn(true);
            }
        }
    }
}
