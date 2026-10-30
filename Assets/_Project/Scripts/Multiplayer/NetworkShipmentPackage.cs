using System.Collections.Generic;
using Shiftworks.Orders;
using Unity.Netcode;
using UnityEngine;

namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 11C bugfix) One-way host -> everyone mirror of a single ShipmentPackage's
    /// AssociatedOrder. ShipmentPackage.Initialize(order) is only ever called on the host
    /// (inside PackingStation.SpawnReadyPackage, now host-authoritative via
    /// NetworkItemInteractionBridge.RequestPack) — a client's own replica of the spawned
    /// package GameObject therefore had AssociatedOrder stuck at null forever, which made
    /// ShippingZone.GetPromptFor (a purely local, display-only read) show "Geçersiz paket"
    /// on that client even though the real delivery (ShippingZone.TryDeliver, which only ever
    /// runs on the host against the HOST's own correctly-Initialize'd copy) was never actually
    /// blocked by this. This component only fixes the display; it does not change what
    /// NetworkItemInteractionBridge.RequestDeliver validates or how TryDeliver itself works.
    ///
    /// The order is identified the same way NetworkEconomyBridge's active-order sync already
    /// does — an index into OrderManager.AvailableOrders — so no new ID scheme is introduced.
    /// </summary>
    public class NetworkShipmentPackage : NetworkBehaviour
    {
        [SerializeField] private ShipmentPackage shipmentPackage;

        private OrderManager _orderManager;

        private readonly NetworkVariable<int> _syncedOrderIndex = new NetworkVariable<int>(
            -1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        public override void OnNetworkSpawn()
        {
            if (shipmentPackage == null)
            {
                shipmentPackage = GetComponent<ShipmentPackage>();
            }

            if (_orderManager == null)
            {
                _orderManager = FindFirstObjectByType<OrderManager>();
            }

            _syncedOrderIndex.OnValueChanged += HandleOrderIndexChanged;

            if (IsServer)
            {
                _syncedOrderIndex.Value = IndexOfOrder(shipmentPackage != null ? shipmentPackage.AssociatedOrder : null);
            }
            else
            {
                ApplyLocally(_syncedOrderIndex.Value);
            }
        }

        public override void OnNetworkDespawn()
        {
            _syncedOrderIndex.OnValueChanged -= HandleOrderIndexChanged;
        }

        private void HandleOrderIndexChanged(int previousValue, int newValue)
        {
            if (IsServer)
            {
                return;
            }

            ApplyLocally(newValue);
        }

        private void ApplyLocally(int index)
        {
            OrderDefinition order = ResolveOrder(index);
            if (order == null || shipmentPackage == null)
            {
                return;
            }

            // Reuses ShipmentPackage's own existing single-player entry point — it does the
            // exact same single assignment a dedicated "RestoreX" method would, so a second
            // one was not worth adding.
            shipmentPackage.Initialize(order);
        }

        private int IndexOfOrder(OrderDefinition order)
        {
            IReadOnlyList<OrderDefinition> allOrders = _orderManager != null ? _orderManager.AvailableOrders : null;
            if (allOrders == null || order == null)
            {
                return -1;
            }

            for (int i = 0; i < allOrders.Count; i++)
            {
                if (allOrders[i] == order)
                {
                    return i;
                }
            }

            return -1;
        }

        private OrderDefinition ResolveOrder(int index)
        {
            IReadOnlyList<OrderDefinition> allOrders = _orderManager != null ? _orderManager.AvailableOrders : null;
            if (allOrders == null || index < 0 || index >= allOrders.Count)
            {
                return null;
            }

            return allOrders[index];
        }
    }
}
