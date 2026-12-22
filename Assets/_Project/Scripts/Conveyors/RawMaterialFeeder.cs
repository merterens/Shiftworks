using System.Collections.Generic;
using Shiftworks.Core.Interaction;
using Shiftworks.Items;
using Shiftworks.Multiplayer;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>
    /// Holds a finite stock count and hands spawned instances to the first conveyor
    /// segment one at a time. Stock is only ever decremented on a confirmed hand-off, so
    /// a full downstream belt simply means the feeder's single pending item waits —
    /// never an unbounded spawn loop.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class RawMaterialFeeder : MonoBehaviour, IInteractable, IConveyorConnectable
    {
        [SerializeField] private ItemDefinition feedItem;
        [SerializeField] private int stock = 5;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private MonoBehaviour outputReceiverBehaviour;

        public int Stock => stock;

        /// <summary>(Stage 13D.4) Read-only peek for NetworkRawMaterialFeederSync — the exact
        /// same "outside code only ever reads, never mutates" rule MachineController.
        /// PendingOutput already follows. Lets the host's sync component notice a freshly
        /// spawned raw material and NetworkObject.Spawn it exactly once, the same pattern
        /// NetworkMachineController already uses for a machine's own output.</summary>
        public CarryableItem PendingItem => _pendingItem;

        /// <summary>(Stage 10) Overwrites remaining stock for a save restore. Any in-flight
        /// _pendingItem (an item already spawned from stock but not yet handed to the first
        /// conveyor — sub-second in practice) is intentionally not separately saved: stock
        /// itself is only ever decremented on a CONFIRMED hand-off, so it's still accurate
        /// without it, and Update() simply spawns a fresh pending item next frame as usual —
        /// no double-count, no loss.</summary>
        public void RestoreStock(int restoredStock)
        {
            stock = Mathf.Max(0, restoredStock);
            if (_pendingItem != null)
            {
                Destroy(_pendingItem.gameObject);
                _pendingItem = null;
            }
        }

        public string InteractionPrompt =>
            feedItem != null ? $"Besleme İstasyonu: {feedItem.DisplayName} Stok {stock}" : "Besleme İstasyonu";

        private IConveyorReceiver _outputReceiver;
        private CarryableItem _pendingItem;

        private void Awake()
        {
            _outputReceiver = outputReceiverBehaviour as IConveyorReceiver;
        }

        private void Update()
        {
            // (Stage 13D.4) A non-host client must never spawn/feed its own independent raw
            // material — see ConveyorSegment.Update()'s identical gate for the full reasoning.
            // Single-player (no bridge) is unaffected.
            if (!SimulationAuthority.IsAuthoritative)
            {
                return;
            }

            if (_pendingItem == null)
            {
                if (stock <= 0 || feedItem == null || feedItem.WorldPrefab == null || spawnPoint == null)
                {
                    return;
                }

                GameObject spawned = Instantiate(feedItem.WorldPrefab, spawnPoint.position, spawnPoint.rotation);
                _pendingItem = spawned.GetComponent<CarryableItem>();
                _pendingItem.BeginAutomatedTransport(spawnPoint.position);
            }

            if (_outputReceiver != null && _outputReceiver.TryAccept(_pendingItem))
            {
                stock--;
                _pendingItem = null;
            }
        }

        // Always lookable so the stock count can be shown; there is nothing for the
        // player to actually do here (feeding is fully automatic), so Interact is a no-op.
        public bool CanInteract(IInteractor interactor) => true;

        public void Interact(IInteractor interactor)
        {
        }

        /// <summary>(Stage 13A) IConveyorConnectable — a feeder is a pure source, so it only
        /// ever offers a single Output point at its spawnPoint; it has no Input. Recomputes
        /// the connection from the serialized outputReceiverBehaviour field directly (not the
        /// cached _outputReceiver, only populated in Awake) — same reasoning, and the same
        /// bug this would otherwise have, as ConveyorSegment.GetConnectionPoints; caught by
        /// live-checking this exact method against the real scene's RawMaterialFeeder via
        /// Unity MCP during Stage 13A (it genuinely reported IsConnected=false despite being
        /// correctly wired, because this scene was never entered into Play Mode this
        /// session).</summary>
        public IReadOnlyList<ConveyorConnectionPoint> GetConnectionPoints()
        {
            if (spawnPoint == null)
            {
                return System.Array.Empty<ConveyorConnectionPoint>();
            }

            bool outputConnected = outputReceiverBehaviour as IConveyorReceiver != null;
            return new[]
            {
                new ConveyorConnectionPoint($"{GetInstanceID()}:Output", ConnectionPointKind.Output,
                    spawnPoint.position, spawnPoint.forward, outputConnected, this,
                    outputConnected ? outputReceiverBehaviour : null),
            };
        }

        /// <summary>(Stage 13C) Wires this feeder's output AFTER construction — the
        /// IConveyorConnectable equivalent of ConveyorSegment.SetNextReceiver, needed so a
        /// player-built conveyor's start can snap onto this feeder's output point (Stage
        /// 13C.2's smart connections) instead of only ever being set once in the Inspector.</summary>
        public void SetOutputReceiver(MonoBehaviour receiverBehaviour)
        {
            outputReceiverBehaviour = receiverBehaviour;
            _outputReceiver = receiverBehaviour as IConveyorReceiver;
        }
    }
}
