using System;
using System.Collections.Generic;
using Shiftworks.Conveyors;
using Shiftworks.Core.Interaction;
using Shiftworks.Economy;
using Shiftworks.Items;
using Shiftworks.Machines;
using Shiftworks.Player;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Shiftworks.Multiplayer
{
    /// <summary>(Stage 13D.3) One client's build request — only the final world-space points are
    /// sent, never a client-asserted "I snapped onto X" claim; the host independently
    /// re-derives any snap by searching its own live ConveyorConnectionFinder state for a free
    /// point within SnapResolutionEpsilon of these points (see
    /// NetworkConveyorBuildBridge.ExecuteBuildOnServerCore). This sidesteps ever needing a
    /// NetworkObjectReference to a RawMaterialFeeder (which has none) and never trusts anything
    /// about connectivity coming from the client.</summary>
    public struct ConveyorBuildRequest : INetworkSerializable
    {
        public Vector3 StartPoint;
        public Vector3 EndPoint;
        public float ManualCurvatureDegrees;
        public FixedString32Bytes ConveyorId;
        public int ReqId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref StartPoint);
            serializer.SerializeValue(ref EndPoint);
            serializer.SerializeValue(ref ManualCurvatureDegrees);
            serializer.SerializeValue(ref ConveyorId);
            serializer.SerializeValue(ref ReqId);
        }
    }

    /// <summary>(Stage 13D.3) Identifies one segment to remove, the same two ways
    /// NetworkConveyorModuleSync's own "next receiver" descriptor resolves things: a
    /// player-placed segment (always networked once a build bridge exists) via
    /// NetworkObjectReference; a scene-baked starter segment (no NetworkObject) via its stable,
    /// unique GameObject name, identical in every client's copy of the same scene file.</summary>
    public struct ConveyorRemovalTargetRef : INetworkSerializable
    {
        public bool IsNetworked;
        public NetworkObjectReference NetworkRef;
        public FixedString64Bytes SceneName;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref IsNetworked);
            serializer.SerializeValue(ref NetworkRef);
            serializer.SerializeValue(ref SceneName);
        }
    }

    /// <summary>(Stage 13D.3) A whole removal selection (single segment or an entire original
    /// build group) sent as ONE request so the host can validate and apply it atomically —
    /// never partially, which sending it as several independent RPCs could risk under packet
    /// loss. Manually loops the array (never relying on a generic array-of-INetworkSerializable
    /// overload) so serialization behavior does not depend on exact Netcode version support for
    /// that pattern.</summary>
    public struct ConveyorRemovalRequest : INetworkSerializable
    {
        public ConveyorRemovalTargetRef[] Targets;
        public int ReqId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            int count = Targets?.Length ?? 0;
            serializer.SerializeValue(ref count);
            if (serializer.IsReader)
            {
                Targets = new ConveyorRemovalTargetRef[count];
            }

            for (int i = 0; i < count; i++)
            {
                bool isNetworked = Targets[i].IsNetworked;
                NetworkObjectReference networkRef = Targets[i].NetworkRef;
                FixedString64Bytes sceneName = Targets[i].SceneName;

                serializer.SerializeValue(ref isNetworked);
                serializer.SerializeValue(ref networkRef);
                serializer.SerializeValue(ref sceneName);

                if (serializer.IsReader)
                {
                    Targets[i] = new ConveyorRemovalTargetRef
                    {
                        IsNetworked = isNetworked, NetworkRef = networkRef, SceneName = sceneName,
                    };
                }
            }

            serializer.SerializeValue(ref ReqId);
        }
    }

    /// <summary>(Stage 13D.4) A remote client's smart-placement request — identifies the target
    /// segment the same way ConveyorRemovalRequest does (reusing ConveyorRemovalTargetRef, which
    /// is itself already INetworkSerializable), plus the carried item (by
    /// NetworkObjectReference — never trusted blindly, the host re-verifies CurrentHolder
    /// itself) and the raw world-space hit point used to compute progress along the segment
    /// (ConveyorSegment.ComputeProgressFor), exactly like single-player's own
    /// PlayerInteractor.TryPlaceOnConveyor.</summary>
    public struct ConveyorPlaceRequest : INetworkSerializable
    {
        public ConveyorRemovalTargetRef Segment;
        public NetworkObjectReference Item;
        public Vector3 HitPoint;
        public int ReqId;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Segment);
            serializer.SerializeValue(ref Item);
            serializer.SerializeValue(ref HitPoint);
            serializer.SerializeValue(ref ReqId);
        }
    }

    /// <summary>(Stage 13D.5) One owner→receiver wiring edge for a non-dynamic owner (a
    /// RawMaterialFeeder, a scene-baked ConveyorSegment or a MachineController — never a
    /// player-placed segment, see NetworkConveyorBuildBridge.GatherNonSyncedWiring's own doc).
    /// Implements INetworkSerializable so it works as a standalone RPC parameter (used directly
    /// by ApplyUpstreamWiringClientRpc) — but LateJoinSnapshot still manually unpacks every
    /// field of every ARRAY element itself rather than calling this type's own NetworkSerialize
    /// per element, mirroring ConveyorRemovalRequest's own established, conservative
    /// array-of-struct pattern exactly.</summary>
    public struct WiringEntryData : INetworkSerializable
    {
        public bool OwnerIsNetworked;
        public NetworkObjectReference OwnerRef;
        public FixedString64Bytes OwnerSceneName;
        public bool HasTarget;
        public bool TargetIsNetworked;
        public NetworkObjectReference TargetRef;
        public FixedString64Bytes TargetSceneName;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref OwnerIsNetworked);
            serializer.SerializeValue(ref OwnerRef);
            serializer.SerializeValue(ref OwnerSceneName);
            serializer.SerializeValue(ref HasTarget);
            serializer.SerializeValue(ref TargetIsNetworked);
            serializer.SerializeValue(ref TargetRef);
            serializer.SerializeValue(ref TargetSceneName);
        }
    }

    /// <summary>(Stage 13D.5) Everything NetworkConveyorBuildBridge.SendLateJoinSnapshot sends a
    /// newly-connected client beyond what NGO's own NetworkObject/NetworkVariable spawn-sync
    /// already carries for free — see that method's own doc for exactly what gap each half
    /// closes.</summary>
    public struct LateJoinSnapshot : INetworkSerializable
    {
        public FixedString64Bytes[] RemovedStarterSegmentNames;
        public WiringEntryData[] Wiring;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            int removedCount = RemovedStarterSegmentNames?.Length ?? 0;
            serializer.SerializeValue(ref removedCount);
            if (serializer.IsReader)
            {
                RemovedStarterSegmentNames = new FixedString64Bytes[removedCount];
            }

            for (int i = 0; i < removedCount; i++)
            {
                FixedString64Bytes name = RemovedStarterSegmentNames[i];
                serializer.SerializeValue(ref name);
                RemovedStarterSegmentNames[i] = name;
            }

            int wiringCount = Wiring?.Length ?? 0;
            serializer.SerializeValue(ref wiringCount);
            if (serializer.IsReader)
            {
                Wiring = new WiringEntryData[wiringCount];
            }

            for (int i = 0; i < wiringCount; i++)
            {
                bool ownerIsNetworked = Wiring[i].OwnerIsNetworked;
                NetworkObjectReference ownerRef = Wiring[i].OwnerRef;
                FixedString64Bytes ownerSceneName = Wiring[i].OwnerSceneName;
                bool hasTarget = Wiring[i].HasTarget;
                bool targetIsNetworked = Wiring[i].TargetIsNetworked;
                NetworkObjectReference targetRef = Wiring[i].TargetRef;
                FixedString64Bytes targetSceneName = Wiring[i].TargetSceneName;

                serializer.SerializeValue(ref ownerIsNetworked);
                serializer.SerializeValue(ref ownerRef);
                serializer.SerializeValue(ref ownerSceneName);
                serializer.SerializeValue(ref hasTarget);
                serializer.SerializeValue(ref targetIsNetworked);
                serializer.SerializeValue(ref targetRef);
                serializer.SerializeValue(ref targetSceneName);

                if (serializer.IsReader)
                {
                    Wiring[i] = new WiringEntryData
                    {
                        OwnerIsNetworked = ownerIsNetworked, OwnerRef = ownerRef, OwnerSceneName = ownerSceneName,
                        HasTarget = hasTarget, TargetIsNetworked = targetIsNetworked, TargetRef = targetRef,
                        TargetSceneName = targetSceneName,
                    };
                }
            }
        }
    }

    /// <summary>(Stage 13D.3) Per-player conveyor permissions. Deliberately NOT a NetworkVariable/
    /// NetworkList — only the HOST ever needs to check these (there is no client-facing
    /// management UI per the brief: "Gelişmiş yönetim UI'ı oluşturma" is explicitly out of
    /// scope), so this stays plain server-side state with zero network-collection-type risk.</summary>
    public struct PlayerConveyorPermission
    {
        public ulong ClientId;
        public bool CanBuild;
        public bool CanRemove;
        public bool CanReverse;
    }

    /// <summary>
    /// (Stage 13D.3) The RPC/validation/permission/idempotency hub for multiplayer conveyor
    /// build/remove/reverse — mirrors NetworkEconomyBridge's own established shape exactly
    /// (singleton Instance; RequestX branches IsServer for a synchronous host-local path vs. a
    /// ServerRpc + targeted ClientRpc round trip for a remote client; a per-request client-side
    /// timeout). The actual world mutation ALWAYS runs through the exact same single-player code
    /// (ConveyorPlacementController.BuildChain/CheckRouteOverlap, ConveyorRemovalController.
    /// DetachUpstreamReference/FindRemainingSegmentsForLine, ConveyorLineReversal.TryReverseLine)
    /// — this class only adds the host-side re-validation, permission/idempotency bookkeeping,
    /// and the network spawn/sync glue (NetworkConveyorModuleSync) on top, never a second copy
    /// of the build/remove/reverse logic itself.
    ///
    /// Every Execute*OnServer method re-validates EVERYTHING fresh against current scene state —
    /// sender identity (ServerRpcParams.Receive.SenderClientId, never anything the client
    /// asserts), permission, distance, target existence, connection/collision rules, current
    /// factory budget, and the real route/cost/refund — exactly the brief's "Client tarafından
    /// gönderilen fiyat, iade veya yetki bilgisine güvenme."
    /// </summary>
    public class NetworkConveyorBuildBridge : NetworkBehaviour
    {
        public static NetworkConveyorBuildBridge Instance { get; private set; }

        public enum PermissionKind { Build, Remove, Reverse }

        [SerializeField] private EconomyManager economyManager;
        [SerializeField] private ConveyorShopTerminal shopTerminal;

        // Same-shaped tolerances as ConveyorPlacementController/ConveyorRemovalController's own
        // serialized fields (maxPointDistance=10, interactionDistance=8) plus a flat latency/
        // movement buffer — never trusted blindly, just generous enough that a legitimately
        // nearby player is never refused for the time an RPC round trip takes.
        [SerializeField] private float maxBuildDistance = 12f;
        [SerializeField] private float maxRemovalDistance = 10f;
        [SerializeField] private float maxReverseDistance = 10f;
        [SerializeField] private float maxRouteLength = 30f;

        // (Stage 13D.4) Deliberately separate from maxBuildDistance/maxRemovalDistance above —
        // placing a carried item is a close-range action (same interactionDistance class as
        // pickup/feed/drop), not a construction-range one.
        [SerializeField] private float maxPlaceDistance = 6f;

        private const float SnapResolutionEpsilon = 0.05f;
        private const float RequestTimeoutSeconds = 6f;

        private bool _referencesValid;

        private readonly Dictionary<ulong, PlayerConveyorPermission> _permissions = new();

        // (Stage 13D.5) Scene-baked starter segments have no NetworkObject (see
        // ExecuteRemoveOnServerCore's "else" branch) — their removal reaches an ALREADY-
        // connected client only via the one-shot DestroySceneObjectClientRpc below. A client
        // that connects AFTER that RPC already fired would otherwise never find out, and would
        // show a starter segment the host has long since destroyed. This set is the host's own
        // durable memory of "which starter segments are gone," replayed to every late joiner by
        // SendLateJoinSnapshot.
        private readonly HashSet<string> _removedStarterSegmentNames = new();

        private readonly IdempotencyCache<BuildResult> _buildCache = new();
        private readonly IdempotencyCache<RemoveResult> _removeCache = new();
        private readonly IdempotencyCache<ReverseResult> _reverseCache = new();
        private readonly IdempotencyCache<PlaceResult> _placeCache = new();

        private int _nextReqId = 1;

        private Action<bool, string> _pendingBuildCallback;
        private float _buildRequestElapsed;
        private Action<bool, string, int> _pendingRemoveCallback;
        private float _removeRequestElapsed;
        private Action<bool, string> _pendingReverseCallback;
        private float _reverseRequestElapsed;
        private Action<bool, string> _pendingPlaceCallback;
        private float _placeRequestElapsed;

        private readonly struct BuildResult
        {
            public readonly bool Success;
            public readonly string Reason;
            public BuildResult(bool success, string reason) { Success = success; Reason = reason; }
        }

        private readonly struct RemoveResult
        {
            public readonly bool Success;
            public readonly string Reason;
            public readonly int Refund;
            public RemoveResult(bool success, string reason, int refund) { Success = success; Reason = reason; Refund = refund; }
        }

        private readonly struct ReverseResult
        {
            public readonly bool Success;
            public readonly string Reason;
            public ReverseResult(bool success, string reason) { Success = success; Reason = reason; }
        }

        private readonly struct PlaceResult
        {
            public readonly bool Success;
            public readonly string Reason;
            public PlaceResult(bool success, string reason) { Success = success; Reason = reason; }
        }

        /// <summary>(Stage 13D.3) Fixes the confirmed gap in the existing reqId pattern
        /// (NetworkItemInteractionBridge's own counter is diagnostic-only, never checked) — a
        /// bounded, per-client, per-operation-type cache of already-processed requests. Repeating
        /// the same reqId (a retried RPC after a dropped ack, for instance) replays the cached
        /// result instead of re-running the mutation a second time, satisfying "aynı isteğin
        /// tekrarlanması ikinci işlem veya para iadesi oluşturmamalı."</summary>
        private class IdempotencyCache<TResult>
        {
            private const int CapacityPerClient = 64;
            private readonly Dictionary<ulong, Dictionary<int, TResult>> _results = new();
            private readonly Dictionary<ulong, Queue<int>> _order = new();

            public bool TryGet(ulong clientId, int reqId, out TResult result)
            {
                result = default;
                return _results.TryGetValue(clientId, out Dictionary<int, TResult> byReq) && byReq.TryGetValue(reqId, out result);
            }

            public void Store(ulong clientId, int reqId, TResult result)
            {
                if (!_results.TryGetValue(clientId, out Dictionary<int, TResult> byReq))
                {
                    byReq = new Dictionary<int, TResult>();
                    _results[clientId] = byReq;
                    _order[clientId] = new Queue<int>();
                }

                if (!byReq.ContainsKey(reqId))
                {
                    _order[clientId].Enqueue(reqId);
                    while (_order[clientId].Count > CapacityPerClient)
                    {
                        byReq.Remove(_order[clientId].Dequeue());
                    }
                }

                byReq[reqId] = result;
            }

            /// <summary>(Stage 13D.6) Without this, a client that disconnects (and especially
            /// one that disconnects and reconnects repeatedly over a long session — every
            /// reconnect gets a brand-new NGO clientId, never the old one) leaves its entries
            /// here forever, since nothing else ever removes a clientId once added. Safe no-op
            /// for a clientId that was never cached.</summary>
            public void Purge(ulong clientId)
            {
                _results.Remove(clientId);
                _order.Remove(clientId);
            }
        }

        private void Awake() => ResolveMissingReferences();

        public override void OnNetworkSpawn()
        {
            Instance = this;
            ResolveMissingReferences();

            if (IsServer && NetworkManager != null)
            {
                NetworkManager.OnClientConnectedCallback += HandleClientConnected;
                NetworkManager.OnClientDisconnectCallback += HandleClientDisconnected;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (NetworkManager != null)
            {
                NetworkManager.OnClientConnectedCallback -= HandleClientConnected;
                NetworkManager.OnClientDisconnectCallback -= HandleClientDisconnected;
            }
        }

        /// <summary>(Stage 13D.6) Fires once per client that disconnects (host-side only,
        /// subscribed the same way as HandleClientConnected). Purges every per-client
        /// bookkeeping dictionary this bridge owns — without this, _buildCache/_removeCache/
        /// _reverseCache/_placeCache/_permissions would each keep one dead entry PER CLIENT
        /// EVER CONNECTED, forever, for the life of the host process (a long session with many
        /// reconnects would grow these without bound). This is also the de-facto policy for
        /// "what happens to a reconnecting player's permissions/pending requests": NGO assigns
        /// a brand-new clientId on every connection (never reuses an old one for the same
        /// physical player reconnecting), so once that old clientId's entries are gone, a
        /// reconnecting player's NEXT request always starts completely fresh under its NEW
        /// clientId — default (all-true) permissions, no stale idempotency-cache hits, no
        /// leftover removal/build locks (none of those can outlive a single synchronous
        /// Execute*OnServerCore call in the first place, see ConveyorSegment.
        /// IsClaimedForRemoval's own doc). This is a deliberate design decision, not an
        /// oversight: permissions here are tied to the connection session, not to a persistent
        /// player identity, since the project has no such identity system yet.</summary>
        private void HandleClientDisconnected(ulong clientId)
        {
            if (!IsServer)
            {
                return;
            }

            PurgeClientState(clientId);
        }

        private void PurgeClientState(ulong clientId)
        {
            _buildCache.Purge(clientId);
            _removeCache.Purge(clientId);
            _reverseCache.Purge(clientId);
            _placeCache.Purge(clientId);
            _permissions.Remove(clientId);
        }

        /// <summary>(Stage 13D.5) Fires once per client NGO considers "connected" — including
        /// the host's own local client, which is explicitly excluded (ServerClientId) since the
        /// host's own scene state is already the ground truth, never a mirror of itself. By this
        /// point NGO has already queued the connecting client's initial full sync of every
        /// currently-spawned NetworkObject (dynamic segments' own NetworkConveyorModuleSync
        /// NetworkVariable included — that half is "free" per EK-10) — this only has to carry
        /// the two things that are NOT NetworkObject-backed: starter-segment removal and
        /// non-dynamic-owner (feeder/scene segment/machine) wiring.</summary>
        private void HandleClientConnected(ulong clientId)
        {
            if (!IsServer || NetworkManager == null || clientId == NetworkManager.ServerClientId)
            {
                return;
            }

            SendLateJoinSnapshot(clientId);
        }

        private void ResolveMissingReferences()
        {
            if (economyManager == null)
            {
                economyManager = FindFirstObjectByType<EconomyManager>();
            }

            if (shopTerminal == null)
            {
                shopTerminal = FindFirstObjectByType<ConveyorShopTerminal>();
            }

            _referencesValid = economyManager != null && shopTerminal != null;
            if (!_referencesValid)
            {
                Debug.LogError("[Shiftworks][MP] NetworkConveyorBuildBridge: EconomyManager/ConveyorShopTerminal sahnede bulunamadı.");
            }
        }

        private void Update()
        {
            CheckBuildTimeout();
            CheckRemoveTimeout();
            CheckReverseTimeout();
            CheckPlaceTimeout();
        }

        private void CheckBuildTimeout()
        {
            if (_pendingBuildCallback == null)
            {
                return;
            }

            _buildRequestElapsed += Time.deltaTime;
            if (_buildRequestElapsed < RequestTimeoutSeconds)
            {
                return;
            }

            Action<bool, string> callback = _pendingBuildCallback;
            _pendingBuildCallback = null;
            callback.Invoke(false, "İnşa isteği zaman aşımına uğradı (host yanıt vermedi).");
        }

        private void CheckRemoveTimeout()
        {
            if (_pendingRemoveCallback == null)
            {
                return;
            }

            _removeRequestElapsed += Time.deltaTime;
            if (_removeRequestElapsed < RequestTimeoutSeconds)
            {
                return;
            }

            Action<bool, string, int> callback = _pendingRemoveCallback;
            _pendingRemoveCallback = null;
            callback.Invoke(false, "Sökme isteği zaman aşımına uğradı (host yanıt vermedi).", 0);
        }

        private void CheckReverseTimeout()
        {
            if (_pendingReverseCallback == null)
            {
                return;
            }

            _reverseRequestElapsed += Time.deltaTime;
            if (_reverseRequestElapsed < RequestTimeoutSeconds)
            {
                return;
            }

            Action<bool, string> callback = _pendingReverseCallback;
            _pendingReverseCallback = null;
            callback.Invoke(false, "Yön değiştirme isteği zaman aşımına uğradı (host yanıt vermedi).");
        }

        private void CheckPlaceTimeout()
        {
            if (_pendingPlaceCallback == null)
            {
                return;
            }

            _placeRequestElapsed += Time.deltaTime;
            if (_placeRequestElapsed < RequestTimeoutSeconds)
            {
                return;
            }

            Action<bool, string> callback = _pendingPlaceCallback;
            _pendingPlaceCallback = null;
            callback.Invoke(false, "Yerleştirme isteği zaman aşımına uğradı (host yanıt vermedi).");
        }

        private static ClientRpcParams TargetClient(ulong clientId) => new ClientRpcParams
        {
            Send = new ClientRpcSendParams { TargetClientIds = new[] { clientId } },
        };

        // ------------------------------------------------------------------
        // Public request API — called by ConveyorPlacementController/ConveyorRemovalController/
        // ConveyorSegment instead of building/removing/reversing directly.
        // ------------------------------------------------------------------

        public void RequestBuild(ConveyorBuildRequest request, Action<bool, string> onResult)
        {
            if (!_referencesValid)
            {
                onResult?.Invoke(false, "Köprü yapılandırılmamış (bkz. Console hatası)");
                return;
            }

            request.ReqId = _nextReqId++;

            if (IsServer)
            {
                bool success = ExecuteBuildOnServer(request, NetworkManager.LocalClientId, out string reason);
                onResult?.Invoke(success, reason);
                return;
            }

            _pendingBuildCallback = onResult;
            _buildRequestElapsed = 0f;
            RequestBuildServerRpc(request);
        }

        public void RequestRemove(ConveyorRemovalTargetRef[] targets, Action<bool, string, int> onResult)
        {
            if (!_referencesValid)
            {
                onResult?.Invoke(false, "Köprü yapılandırılmamış (bkz. Console hatası)", 0);
                return;
            }

            var request = new ConveyorRemovalRequest { Targets = targets, ReqId = _nextReqId++ };

            if (IsServer)
            {
                bool success = ExecuteRemoveOnServer(request, NetworkManager.LocalClientId, out string reason, out int refund);
                onResult?.Invoke(success, reason, refund);
                return;
            }

            _pendingRemoveCallback = onResult;
            _removeRequestElapsed = 0f;
            RequestRemoveServerRpc(request);
        }

        /// <summary>(Stage 13D.4) Host-validated, atomic twin of single-player's own
        /// PlayerInteractor.TryPlaceOnConveyor — fixes the confirmed multiplayer gap where G
        /// always did a plain physical drop (NetworkItemInteractionBridge.RequestDrop),
        /// bypassing smart placement entirely. `segment`/`hitPoint` are resolved locally by the
        /// caller (a raycast against what the player is actually looking at) purely to build the
        /// request; the host re-resolves the real segment from `segment`'s ref and re-verifies
        /// everything (ownership, range, occupancy/power) itself before ever touching the item —
        /// nothing about the client's claim is trusted.</summary>
        public void RequestPlaceOnConveyor(ConveyorSegment segment, CarryableItem item, Vector3 hitPoint,
            IInteractor requester, Action<bool, string> onResult)
        {
            if (!_referencesValid)
            {
                onResult?.Invoke(false, "Köprü yapılandırılmamış (bkz. Console hatası)");
                return;
            }

            NetworkObject itemNetworkObject = item != null ? item.GetComponent<NetworkObject>() : null;
            if (itemNetworkObject == null || !itemNetworkObject.IsSpawned)
            {
                onResult?.Invoke(false, "Ürün ağa bağlı değil.");
                return;
            }

            var request = new ConveyorPlaceRequest
            {
                Segment = ConveyorRemovalController.ResolveRemovalTargetRef(segment),
                Item = itemNetworkObject,
                HitPoint = hitPoint,
                ReqId = _nextReqId++,
            };

            if (IsServer)
            {
                bool success = ExecutePlaceOnConveyorOnServer(request, NetworkManager.LocalClientId, requester, out string reason);
                onResult?.Invoke(success, reason);
                return;
            }

            _pendingPlaceCallback = onResult;
            _placeRequestElapsed = 0f;
            RequestPlaceOnConveyorServerRpc(request);
        }

        /// <summary>(Stage 13D.3, documented scope cut) The Tab-key ALTERNATIVE route suggestion
        /// stays host-only for now — unlike the primary route, an alternative is a two-leg
        /// detour via a waypoint the client would have to additionally transmit and the host
        /// re-validate, which this stage does not implement (see ConveyorPlacementController.
        /// ConfirmAlternativePlacement's own gate). When the HOST itself builds one locally
        /// (exactly like single-player), this still pushes the result to every other client —
        /// only the REQUEST path for a non-host client is the part left undone, not the sync.</summary>
        public List<ConveyorSegment> HostBuildChainAndSync(ConveyorDefinition definition, IReadOnlyList<ConveyorCurveTile> tiles,
            int chargedTotal, ConveyorConnectionPoint? startSnap, ConveyorConnectionPoint? endSnap)
        {
            if (!IsServer)
            {
                return new List<ConveyorSegment>();
            }

            List<ConveyorSegment> segments = ConveyorPlacementController.BuildChain(definition, tiles, chargedTotal, startSnap, endSnap, out _);
            SpawnAndSyncChain(definition, segments, tiles, startSnap, endSnap);
            return segments;
        }

        public void RequestReverse(string lineId, Action<bool, string> onResult)
        {
            if (!_referencesValid)
            {
                onResult?.Invoke(false, "Köprü yapılandırılmamış (bkz. Console hatası)");
                return;
            }

            int reqId = _nextReqId++;

            if (IsServer)
            {
                bool success = ExecuteReverseOnServer(lineId, NetworkManager.LocalClientId, reqId, out string reason);
                onResult?.Invoke(success, reason);
                return;
            }

            _pendingReverseCallback = onResult;
            _reverseRequestElapsed = 0f;
            RequestReverseServerRpc(lineId, reqId);
        }

        // ------------------------------------------------------------------
        // ServerRpc / ClientRpc plumbing (remote client round trip only — host's own request
        // above never reaches these, it calls Execute*OnServer directly).
        // ------------------------------------------------------------------

        [ServerRpc(RequireOwnership = false)]
        private void RequestBuildServerRpc(ConveyorBuildRequest request, ServerRpcParams rpcParams = default)
        {
            ulong senderClientId = rpcParams.Receive.SenderClientId;
            bool success = false;
            string reason = "Sunucu hatası.";
            try
            {
                success = ExecuteBuildOnServer(request, senderClientId, out reason);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Shiftworks][MP] RequestBuildServerRpc İSTİSNA: {exception}");
            }

            NotifyBuildResultClientRpc(success, reason, TargetClient(senderClientId));
        }

        [ClientRpc]
        private void NotifyBuildResultClientRpc(bool success, string reason, ClientRpcParams rpcParams = default)
        {
            Action<bool, string> callback = _pendingBuildCallback;
            _pendingBuildCallback = null;
            callback?.Invoke(success, reason);
        }

        [ServerRpc(RequireOwnership = false)]
        private void RequestRemoveServerRpc(ConveyorRemovalRequest request, ServerRpcParams rpcParams = default)
        {
            ulong senderClientId = rpcParams.Receive.SenderClientId;
            bool success = false;
            string reason = "Sunucu hatası.";
            int refund = 0;
            try
            {
                success = ExecuteRemoveOnServer(request, senderClientId, out reason, out refund);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Shiftworks][MP] RequestRemoveServerRpc İSTİSNA: {exception}");
            }

            NotifyRemoveResultClientRpc(success, reason, refund, TargetClient(senderClientId));
        }

        [ClientRpc]
        private void NotifyRemoveResultClientRpc(bool success, string reason, int refund, ClientRpcParams rpcParams = default)
        {
            Action<bool, string, int> callback = _pendingRemoveCallback;
            _pendingRemoveCallback = null;
            callback?.Invoke(success, reason, refund);
        }

        [ServerRpc(RequireOwnership = false)]
        private void RequestReverseServerRpc(string lineId, int reqId, ServerRpcParams rpcParams = default)
        {
            ulong senderClientId = rpcParams.Receive.SenderClientId;
            bool success = false;
            string reason = "Sunucu hatası.";
            try
            {
                success = ExecuteReverseOnServer(lineId, senderClientId, reqId, out reason);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Shiftworks][MP] RequestReverseServerRpc İSTİSNA: {exception}");
            }

            NotifyReverseResultClientRpc(success, reason, TargetClient(senderClientId));
        }

        [ClientRpc]
        private void NotifyReverseResultClientRpc(bool success, string reason, ClientRpcParams rpcParams = default)
        {
            Action<bool, string> callback = _pendingReverseCallback;
            _pendingReverseCallback = null;
            callback?.Invoke(success, reason);
        }

        [ServerRpc(RequireOwnership = false)]
        private void RequestPlaceOnConveyorServerRpc(ConveyorPlaceRequest request, ServerRpcParams rpcParams = default)
        {
            ulong senderClientId = rpcParams.Receive.SenderClientId;
            bool success = false;
            string reason = "Sunucu hatası.";
            try
            {
                success = ExecutePlaceOnConveyorOnServer(request, senderClientId, null, out reason);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Shiftworks][MP] RequestPlaceOnConveyorServerRpc İSTİSNA: {exception}");
            }

            NotifyPlaceOnConveyorResultClientRpc(success, reason, TargetClient(senderClientId));
        }

        [ClientRpc]
        private void NotifyPlaceOnConveyorResultClientRpc(bool success, string reason, ClientRpcParams rpcParams = default)
        {
            Action<bool, string> callback = _pendingPlaceCallback;
            _pendingPlaceCallback = null;
            callback?.Invoke(success, reason);
        }

        private PlayerInteractor ResolveRequester(ulong clientId)
        {
            NetworkObject playerObject = NetworkManager != null && NetworkManager.SpawnManager != null
                ? NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId)
                : null;
            return playerObject != null ? playerObject.GetComponent<PlayerInteractor>() : null;
        }

        // ------------------------------------------------------------------
        // Server-side execution — idempotency-cached wrappers around the real *Core logic.
        // ------------------------------------------------------------------

        private bool ExecuteBuildOnServer(ConveyorBuildRequest request, ulong senderClientId, out string reason)
        {
            if (_buildCache.TryGet(senderClientId, request.ReqId, out BuildResult cached))
            {
                reason = cached.Reason;
                return cached.Success;
            }

            bool success = ExecuteBuildOnServerCore(request, senderClientId, out reason);
            _buildCache.Store(senderClientId, request.ReqId, new BuildResult(success, reason));
            return success;
        }

        private bool ExecuteRemoveOnServer(ConveyorRemovalRequest request, ulong senderClientId, out string reason, out int refund)
        {
            if (_removeCache.TryGet(senderClientId, request.ReqId, out RemoveResult cached))
            {
                reason = cached.Reason;
                refund = cached.Refund;
                return cached.Success;
            }

            bool success = ExecuteRemoveOnServerCore(request, senderClientId, out reason, out refund);
            _removeCache.Store(senderClientId, request.ReqId, new RemoveResult(success, reason, refund));
            return success;
        }

        private bool ExecuteReverseOnServer(string lineId, ulong senderClientId, int reqId, out string reason)
        {
            if (_reverseCache.TryGet(senderClientId, reqId, out ReverseResult cached))
            {
                reason = cached.Reason;
                return cached.Success;
            }

            bool success = ExecuteReverseOnServerCore(lineId, senderClientId, out reason);
            _reverseCache.Store(senderClientId, reqId, new ReverseResult(success, reason));
            return success;
        }

        private bool ExecutePlaceOnConveyorOnServer(ConveyorPlaceRequest request, ulong senderClientId, IInteractor localRequester, out string reason)
        {
            if (_placeCache.TryGet(senderClientId, request.ReqId, out PlaceResult cached))
            {
                reason = cached.Reason;
                return cached.Success;
            }

            bool success = ExecutePlaceOnConveyorOnServerCore(request, senderClientId, localRequester, out reason);
            _placeCache.Store(senderClientId, request.ReqId, new PlaceResult(success, reason));
            return success;
        }

        // ------------------------------------------------------------------
        // Real validation + mutation. Every one of these re-derives EVERYTHING from current
        // scene state — nothing from the request is trusted beyond "a point in space"/"an id
        // string"/"a target reference to re-resolve", per the brief's explicit instruction.
        // ------------------------------------------------------------------

        private bool ExecuteBuildOnServerCore(ConveyorBuildRequest request, ulong senderClientId, out string reason)
        {
            reason = "";

            if (!HasPermission(senderClientId, PermissionKind.Build))
            {
                reason = "Bu oyuncunun inşa izni yok.";
                return false;
            }

            if (!ValidateDistance(senderClientId, new[] { request.StartPoint, request.EndPoint }, maxBuildDistance))
            {
                reason = "Hedef nokta oyuncudan çok uzak.";
                return false;
            }

            ConveyorDefinition definition = ResolveDefinition(request.ConveyorId.ToString());
            if (definition == null)
            {
                reason = "Bilinmeyen konveyör türü.";
                return false;
            }

            if (!definition.IsValid(out string invalidReason))
            {
                reason = invalidReason;
                return false;
            }

            List<IConveyorConnectable> connectables = ConveyorConnectionFinder.FindAllInScene();

            bool startSnapped = ConveyorConnectionFinder.TryFindSnapTarget(connectables, request.StartPoint,
                ConnectionPointKind.Output, SnapResolutionEpsilon, out ConveyorConnectionPoint startMatch, out Vector3 startTravelDir);
            bool endSnapped = ConveyorConnectionFinder.TryFindSnapTarget(connectables, request.EndPoint,
                ConnectionPointKind.Input, SnapResolutionEpsilon, out ConveyorConnectionPoint endMatch, out Vector3 endTravelDir);

            Vector3? startTangent = startSnapped ? startTravelDir : (Vector3?)null;
            Vector3? endTangent = endSnapped ? endTravelDir : (Vector3?)null;

            ConveyorCurveRouteResult route = ConveyorCurveCalculator.Calculate(request.StartPoint, startTangent,
                request.EndPoint, endTangent, definition.ModuleLength, maxRouteLength, definition.MinTurnRadius,
                request.ManualCurvatureDegrees);

            if (!route.IsValid)
            {
                reason = route.InvalidReason;
                return false;
            }

            ConveyorConnectionPoint? startSnapOpt = startSnapped ? startMatch : (ConveyorConnectionPoint?)null;
            ConveyorConnectionPoint? endSnapOpt = endSnapped ? endMatch : (ConveyorConnectionPoint?)null;

            if (!ConveyorPlacementController.CheckRouteOverlap(definition, route.Tiles, startSnapOpt, endSnapOpt))
            {
                reason = "Çakışma: güzergâh üzerinde bir engel var.";
                return false;
            }

            if (startSnapOpt.HasValue && endSnapOpt.HasValue &&
                ConveyorConnectionFinder.WouldCreateCycle(connectables, startSnapOpt.Value.Owner, endSnapOpt.Value.Owner))
            {
                reason = "Geçersiz bağlantı: bu hat sonsuz bir taşıma döngüsü oluşturur.";
                return false;
            }

            int cost = Mathf.RoundToInt(definition.ComputeCost(route.TotalLength));
            if (economyManager == null || !economyManager.TrySpend(cost))
            {
                reason = "Yetersiz bakiye.";
                return false;
            }

            // (Stage 13D.6/13D.7) Rollback: every failure branch above this point returns BEFORE
            // TrySpend ever runs, so there is nothing to undo for them. From here on, money has
            // already left the shared budget — if Instantiate/Spawn/sync throws for any reason
            // (a missing prefab reference, a NetworkObject already in a bad state, etc.), the
            // player must not be charged for a conveyor that never actually appeared, and no
            // half-built segment may survive the failure. BuildChain itself now cleans up its
            // OWN partially-created tiles before rethrowing (see its own doc) — the only gap
            // left for this catch to close is SpawnAndSyncChain throwing AFTER BuildChain fully
            // succeeded (segments exist, some may already be NetworkObject.Spawn()'d).
            List<ConveyorSegment> segments = null;
            try
            {
                segments = ConveyorPlacementController.BuildChain(definition, route.Tiles, cost,
                    startSnapOpt, endSnapOpt, out _);

                SpawnAndSyncChain(definition, segments, route.Tiles, startSnapOpt, endSnapOpt);
            }
            catch (Exception exception)
            {
                Debug.LogError($"[Shiftworks][MP] Konveyör inşası sırasında istisna (clientId={senderClientId}), " +
                    $"{cost}$ geri iade ediliyor ve yarım kalan segmentler temizleniyor: {exception}");

                if (segments != null)
                {
                    foreach (ConveyorSegment segment in segments)
                    {
                        if (segment == null)
                        {
                            continue;
                        }

                        NetworkObject segmentNetworkObject = segment.GetComponent<NetworkObject>();
                        if (segmentNetworkObject != null && segmentNetworkObject.IsSpawned)
                        {
                            segmentNetworkObject.Despawn(true);
                        }
                        else
                        {
                            Destroy(segment.gameObject);
                        }
                    }
                }

                economyManager.AddFunds(cost);
                reason = "Sunucu hatası (inşa geri alındı).";
                return false;
            }

            Debug.Log($"[Shiftworks][MP] Konveyör inşa edildi (clientId={senderClientId}): uzunluk={route.TotalLength:0.0}m, " +
                $"maliyet={cost}$, segment={segments.Count}.");
            return true;
        }

        /// <summary>(Stage 13D.3) Spawns every freshly-built segment as a NetworkObject and
        /// pushes its full geometry/identity/topology through NetworkConveyorModuleSync — the
        /// only place a built chain becomes visible to anyone other than the host. If the module
        /// prefab is missing NetworkObject/NetworkConveyorModuleSync (Setup/47 never run), the
        /// segment still exists and works for the host exactly as in single-player, it simply
        /// never appears for other clients — logged loudly rather than silently degrading.</summary>
        private void SpawnAndSyncChain(ConveyorDefinition definition, List<ConveyorSegment> segments,
            IReadOnlyList<ConveyorCurveTile> tiles, ConveyorConnectionPoint? startSnap, ConveyorConnectionPoint? endSnap)
        {
            for (int i = 0; i < segments.Count; i++)
            {
                NetworkObject networkObject = segments[i].GetComponent<NetworkObject>();
                if (networkObject == null)
                {
                    Debug.LogWarning($"[Shiftworks][MP] '{segments[i].name}' konveyör modül prefabında NetworkObject yok " +
                        "— önce Setup/47 çalıştırılmalı. Bu segment sadece host'ta görünür kalacak.");
                    continue;
                }

                if (!networkObject.IsSpawned)
                {
                    networkObject.Spawn(true);
                }
            }

            for (int i = 0; i < segments.Count; i++)
            {
                NetworkConveyorModuleSync sync = segments[i].GetComponent<NetworkConveyorModuleSync>();
                if (sync == null)
                {
                    continue;
                }

                ConveyorCurveTile tile = tiles[i];
                var data = new ConveyorModuleSyncData
                {
                    Start = tile.Start,
                    End = tile.End,
                    InstanceId = segments[i].InstanceId,
                    OriginalBuildId = segments[i].OriginalBuildId,
                    LineId = segments[i].LineId,
                    SourceDefinitionId = segments[i].SourceDefinitionId,
                    PurchaseCost = segments[i].PurchaseCost,
                    PowerPerMeterKw = definition.PowerPerMeterKw,
                    ModuleWidth = definition.ModuleWidth,
                    CenterlineSamples = ToVectorArray(tile.CenterlineSamples),
                    CenterlineTangents = ToVectorArray(tile.CenterlineTangents),
                };
                sync.ServerInitialize(data);

                MonoBehaviour next = i < segments.Count - 1
                    ? segments[i + 1]
                    : (endSnap.HasValue ? endSnap.Value.Owner as MonoBehaviour : null);
                sync.ServerUpdateNextReceiver(next);
            }

            // The chain's own first segment is covered above; the EXISTING equipment it snapped
            // onto (which BuildChain already wired locally for the host) still needs its wiring
            // pushed out to every other client — via the segment's own sync component if that
            // owner happens to be an earlier player-placed segment, otherwise via the one-shot
            // scene-object RPC (feeder / scene-baked segment / machine / storage).
            if (startSnap.HasValue && segments.Count > 0)
            {
                PushReceiverUpdate(startSnap.Value.Owner as MonoBehaviour, segments[0]);
            }
        }

        private static Vector3[] ToVectorArray(IReadOnlyList<Vector3> source)
        {
            if (source == null)
            {
                return Array.Empty<Vector3>();
            }

            var array = new Vector3[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                array[i] = source[i];
            }

            return array;
        }

        private bool ExecuteRemoveOnServerCore(ConveyorRemovalRequest request, ulong senderClientId, out string reason, out int refund)
        {
            reason = "";
            refund = 0;

            if (!HasPermission(senderClientId, PermissionKind.Remove))
            {
                reason = "Bu oyuncunun sökme izni yok.";
                return false;
            }

            if (request.Targets == null || request.Targets.Length == 0)
            {
                reason = "Seçim boş.";
                return false;
            }

            var segments = new List<ConveyorSegment>(request.Targets.Length);
            foreach (ConveyorRemovalTargetRef targetRef in request.Targets)
            {
                ConveyorSegment segment = ResolveRemovalTarget(targetRef);
                if (segment == null)
                {
                    reason = "Sökülemez: hedeflerden biri artık mevcut değil.";
                    return false;
                }

                // (Stage 13D.6) Two different players (or two sequential requests for the
                // same player) racing to remove the exact same segment: NGO processes ServerRpcs
                // one at a time, so the two calls never truly overlap — but Unity's Destroy()/
                // NetworkObject.Despawn() can still leave a segment resolvable for the REST of
                // the frame it was called in. Checking (never claiming yet) here, before ANY
                // mutation starts for this whole selection, lets the entire request fail
                // atomically with zero side effects if any target is already mid-removal.
                if (segment.IsClaimedForRemoval)
                {
                    reason = "Sökülemez: hedeflerden biri zaten başka bir işlemle sökülüyor.";
                    return false;
                }

                segments.Add(segment);
            }

            var points = new Vector3[segments.Count];
            for (int i = 0; i < segments.Count; i++)
            {
                points[i] = segments[i].transform.position;
            }

            if (!ValidateDistance(senderClientId, points, maxRemovalDistance))
            {
                reason = "Hedef oyuncudan çok uzak.";
                return false;
            }

            // Only claim now that every target in the selection has passed every check above —
            // from this point on the method always runs through to actual destruction, so no
            // segment is ever left claimed without being removed.
            foreach (ConveyorSegment segment in segments)
            {
                segment.ClaimForRemoval();
            }

            float totalRefund = 0f;
            var affectedLineIds = new HashSet<string>();
            var toDestroy = new List<ConveyorSegment>(segments.Count);

            foreach (ConveyorSegment segment in segments)
            {
                // (Stage 13D.4) The Stage 13D.3 "refuse the whole selection if occupied" guard
                // above this method was lifted now that this segment's occupant is always the
                // host's own, real, single occupant (see ConveyorSegment.Update()'s authority
                // gate) — releasing it here is exactly single-player's own ConfirmRemoval order
                // (release before refund/destroy). The released item keeps its existing
                // NetworkObject/NetworkTransform/NetworkRigidbody replication, so every client
                // sees it land in the same place with no extra sync code.
                if (segment.IsOccupied)
                {
                    segment.ReleaseOccupantForRemoval();
                }

                segment.TryMarkRefunded(out float segmentRefund);
                totalRefund += segmentRefund;

                if (!string.IsNullOrEmpty(segment.LineId))
                {
                    affectedLineIds.Add(segment.LineId);
                }

                DetachUpstreamReferenceNetworked(segment);
                toDestroy.Add(segment);
            }

            refund = Mathf.RoundToInt(totalRefund);
            if (refund > 0 && economyManager != null)
            {
                economyManager.AddFunds(refund);
            }

            foreach (ConveyorSegment segment in toDestroy)
            {
                NetworkObject networkObject = segment.GetComponent<NetworkObject>();
                if (networkObject != null && networkObject.IsSpawned)
                {
                    // Despawn(true) destroys the GameObject on every client via NGO's own
                    // mechanism — no extra RPC needed for a player-placed (networked) segment.
                    networkObject.Despawn(true);
                }
                else
                {
                    string sceneName = segment.gameObject.name;
                    _removedStarterSegmentNames.Add(sceneName);
                    Destroy(segment.gameObject);
                    DestroySceneObjectClientRpc(sceneName);
                }
            }

            foreach (string lineId in affectedLineIds)
            {
                List<ConveyorSegment> remaining = ConveyorRemovalController.FindRemainingSegmentsForLine(lineId);
                ConveyorLineSplit.ReassignLineIdsAfterRemoval(lineId, remaining);

                foreach (ConveyorSegment remainingSegment in remaining)
                {
                    NetworkConveyorModuleSync sync = remainingSegment.GetComponent<NetworkConveyorModuleSync>();
                    sync?.ServerUpdateLineId(remainingSegment.LineId);
                }
            }

            Debug.Log($"[Shiftworks][MP] {segments.Count} konveyör segmenti söküldü (clientId={senderClientId}), iade={refund}$.");
            return true;
        }

        private static ConveyorSegment ResolveRemovalTarget(ConveyorRemovalTargetRef targetRef)
        {
            if (targetRef.IsNetworked)
            {
                return targetRef.NetworkRef.TryGet(out NetworkObject networkObject)
                    ? networkObject.GetComponent<ConveyorSegment>()
                    : null;
            }

            string sceneName = targetRef.SceneName.ToString();
            if (string.IsNullOrEmpty(sceneName))
            {
                return null;
            }

            GameObject sceneObject = GameObject.Find(sceneName);
            return sceneObject != null ? sceneObject.GetComponent<ConveyorSegment>() : null;
        }

        /// <summary>(Stage 13D.3) Bridge-local twin of ConveyorRemovalController.
        /// DetachUpstreamReference — reuses its exact OutputPointsAt decision logic (the one
        /// piece of real "is this candidate feeding the target" judgment) so the two never
        /// drift, but additionally pushes each cleared wiring out to every client, which the
        /// single-player version has no reason to do.</summary>
        private void DetachUpstreamReferenceNetworked(ConveyorSegment target)
        {
            foreach (ConveyorSegment candidate in FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                if (candidate != target && ConveyorRemovalController.OutputPointsAt(candidate, target))
                {
                    candidate.SetNextReceiver(null);
                    PushReceiverUpdate(candidate, null);
                }
            }

            foreach (RawMaterialFeeder feeder in FindObjectsByType<RawMaterialFeeder>(FindObjectsSortMode.None))
            {
                if (ConveyorRemovalController.OutputPointsAt(feeder, target))
                {
                    feeder.SetOutputReceiver(null);
                    PushReceiverUpdate(feeder, null);
                }
            }

            foreach (MachineController machine in FindObjectsByType<MachineController>(FindObjectsSortMode.None))
            {
                if (ConveyorRemovalController.OutputPointsAt(machine, target))
                {
                    machine.SetOutputReceiver(null);
                    PushReceiverUpdate(machine, null);
                }
            }
        }

        /// <summary>Pushes an upstream owner's new receiver to every ALREADY-connected client:
        /// via the owner's own NetworkConveyorModuleSync (persists for late joiners by itself,
        /// same as a build/reversal) when the owner is itself a player-placed segment; otherwise
        /// via a one-shot broadcast RPC — a RawMaterialFeeder, a scene-baked ConveyorSegment or
        /// a MachineController. (Stage 13D.5) The late-join gap this used to have for those
        /// three non-conveyor-sync owner types is now closed separately by SendLateJoinSnapshot,
        /// which re-derives the SAME wiring fresh from current scene state for any client that
        /// connects after this RPC already fired — this method itself still only reaches
        /// clients already in the session at the moment it is called.</summary>
        private void PushReceiverUpdate(MonoBehaviour owner, MonoBehaviour receiver)
        {
            if (owner == null)
            {
                return;
            }

            if (owner is ConveyorSegment ownerSegment && ownerSegment.IsPlayerPlaced)
            {
                NetworkConveyorModuleSync sync = ownerSegment.GetComponent<NetworkConveyorModuleSync>();
                if (sync != null)
                {
                    sync.ServerUpdateNextReceiver(receiver);
                    return;
                }
            }

            ApplyUpstreamWiringClientRpc(BuildWiringEntry(owner, receiver));
        }

        [ClientRpc]
        private void ApplyUpstreamWiringClientRpc(WiringEntryData entry, ClientRpcParams rpcParams = default)
        {
            ApplyWiringEntry(entry);
        }

        /// <summary>(Stage 13D.5) Encodes one owner→receiver wiring edge the same dual way every
        /// other cross-client reference in this file already does: a NetworkObjectReference when
        /// the side in question is networked, otherwise its stable scene GameObject name (unique
        /// per scene, identical in every client's copy of the same scene file). Pure given its
        /// two MonoBehaviour arguments — no NetworkObject needs to be spawned for this to run,
        /// only to later resolve — so it is directly EditMode-testable via reflection.</summary>
        private static WiringEntryData BuildWiringEntry(MonoBehaviour owner, MonoBehaviour receiver)
        {
            NetworkObject ownerNetworkObject = owner.GetComponent<NetworkObject>();
            bool ownerIsNetworked = ownerNetworkObject != null;

            bool hasTarget = receiver != null;
            bool targetIsNetworked = false;
            NetworkObjectReference targetRef = default;
            string targetSceneName = "";
            if (hasTarget)
            {
                NetworkObject targetNetworkObject = receiver.GetComponent<NetworkObject>();
                targetIsNetworked = targetNetworkObject != null;
                targetRef = targetIsNetworked ? new NetworkObjectReference(targetNetworkObject) : default;
                targetSceneName = targetIsNetworked ? "" : receiver.gameObject.name;
            }

            return new WiringEntryData
            {
                OwnerIsNetworked = ownerIsNetworked,
                OwnerRef = ownerIsNetworked ? new NetworkObjectReference(ownerNetworkObject) : default,
                OwnerSceneName = ownerIsNetworked ? "" : owner.gameObject.name,
                HasTarget = hasTarget,
                TargetIsNetworked = targetIsNetworked,
                TargetRef = targetRef,
                TargetSceneName = targetSceneName,
            };
        }

        /// <summary>(Stage 13D.5) Client-side application of one wiring edge — shared by the
        /// live broadcast (ApplyUpstreamWiringClientRpc) and the late-join snapshot
        /// (ApplyLateJoinSnapshotClientRpc) so the two can never drift apart.</summary>
        private static void ApplyWiringEntry(WiringEntryData entry)
        {
            GameObject ownerGo = ResolveSceneOrNetworkedGameObject(entry.OwnerIsNetworked, entry.OwnerRef, entry.OwnerSceneName.ToString());
            if (ownerGo == null)
            {
                return;
            }

            MonoBehaviour receiver = entry.HasTarget
                ? ResolveReceiver(entry.TargetIsNetworked, entry.TargetRef, entry.TargetSceneName.ToString())
                : null;

            ConveyorSegment ownerSegment = ownerGo.GetComponent<ConveyorSegment>();
            if (ownerSegment != null)
            {
                ownerSegment.SetNextReceiver(receiver);
                return;
            }

            RawMaterialFeeder feeder = ownerGo.GetComponent<RawMaterialFeeder>();
            if (feeder != null)
            {
                feeder.SetOutputReceiver(receiver);
                return;
            }

            MachineController machine = ownerGo.GetComponent<MachineController>();
            machine?.SetOutputReceiver(receiver);
        }

        /// <summary>(Stage 13D.5) Re-derives every CURRENT non-dynamic-owner wiring edge directly
        /// from live scene state — never from incremental bookkeeping, which could drift — the
        /// same "re-validate against fresh scene state" philosophy every Execute*OnServerCore
        /// method in this file already follows. A player-placed segment is deliberately excluded
        /// here: its own NetworkConveyorModuleSync NetworkVariable already carries its current
        /// NextReceiver to a late joiner automatically (see that class's own doc), so repeating
        /// it here would be redundant, not merely harmless. OutputStorage is never an owner in
        /// this list by construction — IConveyorConnectable.GetConnectionPoints() never gives it
        /// an Output point, since it is always a terminal sink. Public so it is directly
        /// EditMode-testable with constructed test doubles, no NetworkObject/NetworkManager
        /// involved at all — matching ConveyorConnectionFinder.FindAllInScene's own "fully
        /// EditMode-testable with constructed test doubles" design.</summary>
        public static List<(MonoBehaviour owner, MonoBehaviour receiver)> GatherNonSyncedWiring(
            IReadOnlyList<IConveyorConnectable> connectables)
        {
            var result = new List<(MonoBehaviour owner, MonoBehaviour receiver)>();

            foreach (IConveyorConnectable connectable in connectables)
            {
                if (connectable is ConveyorSegment segment && segment.IsPlayerPlaced)
                {
                    continue;
                }

                var owner = connectable as MonoBehaviour;
                if (owner == null)
                {
                    continue;
                }

                foreach (ConveyorConnectionPoint point in connectable.GetConnectionPoints())
                {
                    if (point.Kind == ConnectionPointKind.Output)
                    {
                        result.Add((owner, point.ConnectedTarget));
                        break;
                    }
                }
            }

            return result;
        }

        /// <summary>(Stage 13D.5) Sends a newly-connected client the two things NGO's own
        /// automatic NetworkObject/NetworkVariable spawn-sync does NOT cover (see this method's
        /// caller for why): which starter segments are already gone, and what every non-dynamic
        /// owner (feeder/scene segment/machine) currently feeds. Both are gathered fresh from
        /// live scene state at the moment this fires — since Unity/NGO's server-side code is
        /// single-threaded, nothing else can mutate that state mid-call, so this can never
        /// observe a half-applied build/remove/placement. The RPC is targeted at only the new
        /// client (never broadcast), and is queued AFTER NGO's own initial object-sync for that
        /// client (OnClientConnectedCallback fires once that sync is already queued), so it can
        /// never race ahead of the baseline state it is layered on top of.</summary>
        private void SendLateJoinSnapshot(ulong clientId)
        {
            var removedNames = new FixedString64Bytes[_removedStarterSegmentNames.Count];
            int i = 0;
            foreach (string name in _removedStarterSegmentNames)
            {
                removedNames[i++] = name;
            }

            List<(MonoBehaviour owner, MonoBehaviour receiver)> wiring = GatherNonSyncedWiring(ConveyorConnectionFinder.FindAllInScene());
            var entries = new WiringEntryData[wiring.Count];
            for (int w = 0; w < wiring.Count; w++)
            {
                entries[w] = BuildWiringEntry(wiring[w].owner, wiring[w].receiver);
            }

            var snapshot = new LateJoinSnapshot { RemovedStarterSegmentNames = removedNames, Wiring = entries };
            ApplyLateJoinSnapshotClientRpc(snapshot, TargetClient(clientId));

            Debug.Log($"[Shiftworks][MP] Late-join anlık görüntüsü gönderildi (clientId={clientId}): " +
                $"{removedNames.Length} sökülmüş başlangıç segmenti, {entries.Length} kablolama kaydı.");
        }

        [ClientRpc]
        private void ApplyLateJoinSnapshotClientRpc(LateJoinSnapshot snapshot, ClientRpcParams rpcParams = default)
        {
            if (snapshot.RemovedStarterSegmentNames != null)
            {
                foreach (FixedString64Bytes nameFs in snapshot.RemovedStarterSegmentNames)
                {
                    string name = nameFs.ToString();
                    if (string.IsNullOrEmpty(name))
                    {
                        continue;
                    }

                    GameObject sceneObject = GameObject.Find(name);
                    if (sceneObject != null)
                    {
                        Destroy(sceneObject);
                    }
                }
            }

            if (snapshot.Wiring != null)
            {
                foreach (WiringEntryData entry in snapshot.Wiring)
                {
                    ApplyWiringEntry(entry);
                }
            }
        }

        [ClientRpc]
        private void DestroySceneObjectClientRpc(string sceneName)
        {
            if (IsServer)
            {
                // Host already destroyed its own local copy synchronously in
                // ExecuteRemoveOnServerCore — this ClientRpc still fires on the host (NGO treats
                // a listen-server as a client of itself), so skip it here to avoid a double
                // Destroy() on an already-gone GameObject.
                return;
            }

            GameObject sceneObject = GameObject.Find(sceneName);
            if (sceneObject != null)
            {
                Destroy(sceneObject);
            }
        }

        private static GameObject ResolveSceneOrNetworkedGameObject(bool isNetworked, NetworkObjectReference networkRef, string sceneName)
        {
            if (isNetworked)
            {
                return networkRef.TryGet(out NetworkObject networkObject) ? networkObject.gameObject : null;
            }

            return !string.IsNullOrEmpty(sceneName) ? GameObject.Find(sceneName) : null;
        }

        private static MonoBehaviour ResolveReceiver(bool isNetworked, NetworkObjectReference networkRef, string sceneName)
        {
            GameObject receiverGo = ResolveSceneOrNetworkedGameObject(isNetworked, networkRef, sceneName);
            if (receiverGo == null)
            {
                return null;
            }

            return receiverGo.GetComponent<ConveyorSegment>() as MonoBehaviour
                ?? receiverGo.GetComponent<MachineController>() as MonoBehaviour
                ?? receiverGo.GetComponent<OutputStorage>();
        }

        private bool ExecuteReverseOnServerCore(string lineId, ulong senderClientId, out string reason)
        {
            reason = "";

            if (!HasPermission(senderClientId, PermissionKind.Reverse))
            {
                reason = "Bu oyuncunun yön değiştirme izni yok.";
                return false;
            }

            if (string.IsNullOrEmpty(lineId))
            {
                reason = "Geçersiz hat kimliği.";
                return false;
            }

            var lineSegments = new List<ConveyorSegment>();
            foreach (ConveyorSegment segment in FindObjectsByType<ConveyorSegment>(FindObjectsSortMode.None))
            {
                if (segment.LineId != lineId)
                {
                    continue;
                }

                // (Stage 13D.6) FindObjectsByType, unlike NetworkObjectReference.TryGet, still
                // returns a segment that Destroy()/NetworkObject.Despawn() has ALREADY been
                // called on for the rest of the frame that call happened in — confirmed live via
                // MCP (a remove-then-reverse pair processed back to back, with no other code
                // between them, still found and successfully reversed the just-removed segment
                // before this check existed). IsClaimedForRemoval is set at the exact point
                // ExecuteRemoveOnServerCore commits to destroying a segment (see that flag's own
                // doc) — checking it here is what "bir oyuncu yön değiştirirken diğerinin hattı
                // sökmesi" actually needs, since NGO's single-threaded sequencing alone is not
                // enough when the two operations query scene state through different APIs with
                // different Destroy-visibility timing.
                if (segment.IsClaimedForRemoval)
                {
                    reason = "Hat bulunamadı (sökülüyor).";
                    return false;
                }

                lineSegments.Add(segment);
            }

            if (lineSegments.Count == 0)
            {
                reason = "Hat bulunamadı.";
                return false;
            }

            var points = new Vector3[lineSegments.Count];
            for (int i = 0; i < lineSegments.Count; i++)
            {
                points[i] = lineSegments[i].transform.position;
            }

            if (!ValidateDistance(senderClientId, points, maxReverseDistance))
            {
                reason = "Hat oyuncudan çok uzak.";
                return false;
            }

            // TryReverseLine itself re-checks occupancy/"is this line really free" fresh — this
            // call is the ONLY mutation, exactly the single-player code path, never duplicated.
            if (!ConveyorLineReversal.TryReverseLine(lineSegments, ConveyorConnectionFinder.FindAllInScene(), out reason))
            {
                return false;
            }

            foreach (ConveyorSegment segment in lineSegments)
            {
                NetworkConveyorModuleSync sync = segment.GetComponent<NetworkConveyorModuleSync>();
                if (sync == null)
                {
                    continue;
                }

                sync.ServerNotifyReversed();
                sync.ServerUpdateNextReceiver(ResolveCurrentNextReceiver(segment));
            }

            Debug.Log($"[Shiftworks][MP] Konveyör hattı yönü değiştirildi (clientId={senderClientId}, lineId={lineId}).");
            return true;
        }

        /// <summary>(Stage 13D.4) No PlayerConveyorPermission gate here on purpose — placing a
        /// carried item is a core gameplay action every player keeps regardless of build/remove/
        /// reverse authorization, exactly like pickup/feed/drop/withdraw already have none.
        /// CurrentHolder is re-checked against the resolved requester (never the client's own
        /// claim) before the item is ever touched, mirroring NetworkItemInteractionBridge.
        /// ExecuteFeedOnServer's own anti-spoof pattern.</summary>
        private bool ExecutePlaceOnConveyorOnServerCore(ConveyorPlaceRequest request, ulong senderClientId, IInteractor localRequester, out string reason)
        {
            reason = "";

            ConveyorSegment segment = ResolveRemovalTarget(request.Segment);
            if (segment == null)
            {
                reason = "Hedef konveyör artık mevcut değil.";
                return false;
            }

            // (Stage 13D.6) Same hazard as ExecuteReverseOnServerCore's own IsClaimedForRemoval
            // check: for a scene-baked segment, ResolveRemovalTarget's GameObject.Find(sceneName)
            // still resolves it for the rest of the frame a remove was already committed in.
            // Placing an item onto a segment that is about to be destroyed would leave that item
            // automated-transport-bound to a MonoBehaviour that no longer exists the moment the
            // deferred Destroy() actually runs — permanently unrecoverable by the player, the
            // same failure shape Stage 13C.9 fixed for a genuinely receiverless dead end.
            if (segment.IsClaimedForRemoval)
            {
                reason = "Hedef konveyör artık mevcut değil (sökülüyor).";
                return false;
            }

            if (!request.Item.TryGet(out NetworkObject itemNetworkObject))
            {
                reason = "Ürün artık mevcut değil.";
                return false;
            }

            CarryableItem item = itemNetworkObject.GetComponent<CarryableItem>();
            if (item == null)
            {
                reason = "Geçersiz ürün.";
                return false;
            }

            IInteractor requester = localRequester ?? ResolveRequester(senderClientId);
            if (requester == null || item.CurrentHolder != requester)
            {
                reason = "Bu ürünü taşıyan oyuncu isteği gönderen değil.";
                return false;
            }

            if (!ValidateDistance(senderClientId, new[] { segment.transform.position }, maxPlaceDistance))
            {
                reason = "Hedef oyuncudan çok uzak.";
                return false;
            }

            if (!segment.CanAcceptItemNow())
            {
                reason = "Konveyör şu anda ürün kabul edemiyor (dolu veya elektriksiz).";
                return false;
            }

            // Atomic, exactly like single-player's own TryPlaceOnConveyor: the item only ever
            // leaves the player's hand once the target is confirmed to actually accept it.
            float progress = segment.ComputeProgressFor(request.HitPoint);
            item.Drop();
            if (!segment.TryAcceptAtProgress(item, progress))
            {
                reason = "Yerleştirme başarısız (konveyör aniden doldu).";
                return false;
            }

            return true;
        }

        private static MonoBehaviour ResolveCurrentNextReceiver(ConveyorSegment segment)
        {
            foreach (ConveyorConnectionPoint point in segment.GetConnectionPoints())
            {
                if (point.Kind == ConnectionPointKind.Output)
                {
                    return point.ConnectedTarget;
                }
            }

            return null;
        }

        private ConveyorDefinition ResolveDefinition(string conveyorId)
        {
            if (shopTerminal != null && shopTerminal.Definition != null && shopTerminal.Definition.ConveyorId == conveyorId)
            {
                return shopTerminal.Definition;
            }

            return null;
        }

        private bool HasPermission(ulong clientId, PermissionKind kind)
        {
            // The host is never restrictable by its own rule set — the brief's "host her
            // oyuncunun... yetkisini kısıtlayabilmeli" is about restricting OTHER players.
            if (NetworkManager != null && clientId == NetworkManager.ServerClientId)
            {
                return true;
            }

            if (!_permissions.TryGetValue(clientId, out PlayerConveyorPermission permission))
            {
                // Stage 13D.3, Decision 3: "Varsayılan olarak tüm oyuncular eşit yetkiye sahip."
                return true;
            }

            return kind switch
            {
                PermissionKind.Build => permission.CanBuild,
                PermissionKind.Remove => permission.CanRemove,
                PermissionKind.Reverse => permission.CanReverse,
                _ => true,
            };
        }

        /// <summary>Host-only, test-callable (via reflection or a future admin UI neither of
        /// which this stage builds) — explicitly restricts or restores one player's conveyor
        /// permissions. No-op for the host's own ClientId (see HasPermission).</summary>
        public void SetPlayerPermission(ulong clientId, bool canBuild, bool canRemove, bool canReverse)
        {
            _permissions[clientId] = new PlayerConveyorPermission
            {
                ClientId = clientId, CanBuild = canBuild, CanRemove = canRemove, CanReverse = canReverse,
            };
        }

        public bool TryGetPlayerPermission(ulong clientId, out PlayerConveyorPermission permission) =>
            _permissions.TryGetValue(clientId, out permission);

        private bool ValidateDistance(ulong senderClientId, IReadOnlyList<Vector3> points, float maxDistance)
        {
            if (!TryGetPlayerPositionOnServer(senderClientId, out Vector3 playerPosition))
            {
                // No resolvable player object — only ever happens for a host-local call made
                // before its own player has spawned, or a test harness with no
                // NetworkPlayerSetup in the scene. A REMOTE client's request always has a real
                // spawned player object by the time it can send the RPC at all, so failing OPEN
                // here never weakens validation against an actual remote attacker.
                return true;
            }

            foreach (Vector3 point in points)
            {
                if (Vector3.Distance(playerPosition, point) <= maxDistance)
                {
                    return true;
                }
            }

            return false;
        }

        private bool TryGetPlayerPositionOnServer(ulong clientId, out Vector3 position)
        {
            position = default;
            NetworkObject playerObject = NetworkManager != null && NetworkManager.SpawnManager != null
                ? NetworkManager.SpawnManager.GetPlayerNetworkObject(clientId)
                : null;

            if (playerObject == null)
            {
                return false;
            }

            position = playerObject.transform.position;
            return true;
        }
    }
}
