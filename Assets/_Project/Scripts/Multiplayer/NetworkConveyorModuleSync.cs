using System.Collections.Generic;
using Shiftworks.Conveyors;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 13D.3) One instance of this sits on every conveyor module prefab instance,
    /// mirroring NetworkMachineController/NetworkOutputStorage's own "thin sync component next
    /// to the real single-oyuncu authority class" shape. ConveyorSegment itself is NOT touched —
    /// this only replicates the geometry/identity/topology a host-built segment already has so a
    /// non-host client's own copy (spawned by NGO from the same prefab, starting from the
    /// prefab's default StartPoint/EndPoint/belt mesh) can reconstruct the EXACT same real
    /// segment locally.
    ///
    /// Deterministic sync strategy (the brief's "dinamik mesh... deterministik şekilde
    /// senkronize edilebilmesini sağla"): rather than trying to re-run ConveyorCurveCalculator
    /// client-side and hope it reproduces bit-identical samples (fragile — manual curvature,
    /// snap-resolved tangents and the free 3D height tolerance all depend on world state only
    /// the host fully re-validated), the HOST computes the tile's real geometry exactly once
    /// (the same computation its own local build already does) and ships the finished
    /// CenterlineSamples/Tangents + Start/End directly, inside the ONE NetworkVariable this class
    /// owns. A client that receives this applies it verbatim — the same data in means the same
    /// mesh/collider/transform out, on every machine, by construction, not by hoping the math
    /// matches.
    ///
    /// Topology (who feeds into whom) is carried the same way: NextReceiverSegment/
    /// NextReceiverEquipment NetworkObjectReferences, resolved by the host at build/remove/
    /// reverse time and re-applied locally by every client via ConveyorSegment's own existing
    /// SetNextReceiver — so each client's own local simulation (still per-client, still Stage
    /// 13D.4's job to make host-authoritative) stays correctly WIRED even though item movement
    /// itself isn't synced yet.
    ///
    /// Host does not read its own data back out — IsServer builds/removes/reverses using the
    /// exact same local ConveyorPlacementController/ConveyorRemovalController/
    /// ConveyorLineReversal code single-player already uses; this component on the host side only
    /// ever WRITES the mirror for everyone else.
    /// </summary>
    public class NetworkConveyorModuleSync : NetworkBehaviour
    {
        [SerializeField] private ConveyorSegment segment;

        private readonly NetworkVariable<ConveyorModuleSyncData> _data = new NetworkVariable<ConveyorModuleSyncData>(
            default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private int _lastAppliedReversalVersion;

        /// <summary>Scene-wide lookup by InstanceId — resolving "which already-spawned networked
        /// segment is segment X's next receiver" needs a way to find a sync component by the
        /// stable identity its own ConveyorSegment carries, on every machine, without relying on
        /// FindObjectsByType's unordered enumeration matching anything (it never needs to —
        /// InstanceId equality is exact).</summary>
        private static readonly Dictionary<string, NetworkConveyorModuleSync> ByInstanceId = new();

        private void Awake()
        {
            if (segment == null)
            {
                segment = GetComponent<ConveyorSegment>();
            }
        }

        public override void OnNetworkSpawn()
        {
            if (segment != null && !string.IsNullOrEmpty(segment.InstanceId))
            {
                ByInstanceId[segment.InstanceId] = this;
            }

            _data.OnValueChanged += HandleDataChanged;

            if (!IsServer)
            {
                ApplyLocally(_data.Value);
            }
        }

        public override void OnNetworkDespawn()
        {
            _data.OnValueChanged -= HandleDataChanged;

            if (segment != null && ByInstanceId.TryGetValue(segment.InstanceId, out NetworkConveyorModuleSync current) && current == this)
            {
                ByInstanceId.Remove(segment.InstanceId);
            }
        }

        private void HandleDataChanged(ConveyorModuleSyncData previous, ConveyorModuleSyncData current)
        {
            if (IsServer)
            {
                return;
            }

            ApplyLocally(current);
        }

        /// <summary>Host-only. Called once, right after Spawn, with the exact geometry/identity
        /// the host's own local build already produced — never recomputed a second time here.</summary>
        public void ServerInitialize(ConveyorModuleSyncData data)
        {
            if (!IsServer)
            {
                return;
            }

            _data.Value = data;
        }

        /// <summary>Host-only. Updates just the topology half (next receiver) without touching
        /// this module's own already-correct geometry — used after a build wires a chain
        /// together, after a reversal re-points every segment, or after a neighboring removal
        /// nulls this segment's own next receiver. Pass null to clear (open end/back-pressure).
        /// The receiver can be ANY of ConveyorSegment/MachineController/OutputStorage — a
        /// player-placed segment or a machine/storage (both always networked) resolve via
        /// NetworkObjectReference; a scene-baked segment (no NetworkObject at all) resolves via
        /// its own stable GameObject name instead, which is why this takes the general
        /// MonoBehaviour rather than something NetworkObject-shaped.</summary>
        public void ServerUpdateNextReceiver(MonoBehaviour receiver)
        {
            if (!IsServer)
            {
                return;
            }

            ConveyorModuleSyncData data = _data.Value;
            data.HasNextReceiver = receiver != null;
            data.NextReceiverIsNetworked = false;
            data.NextReceiverNetworkRef = default;
            data.NextReceiverSceneName = default;

            if (receiver != null)
            {
                NetworkObject networkObject = receiver.GetComponent<NetworkObject>();
                if (networkObject != null)
                {
                    data.NextReceiverIsNetworked = true;
                    data.NextReceiverNetworkRef = networkObject;
                }
                else
                {
                    data.NextReceiverSceneName = receiver.gameObject.name;
                }
            }

            _data.Value = data;
        }

        /// <summary>Host-only. ConveyorSegment.ReverseOwnDirection() only swaps WHICH Transform
        /// reference is "start" vs "end" — both keep their real world positions (see that
        /// method's own doc), so the belt's world-space mesh/positions need no resync at all.
        /// What DOES need to reach clients is the fact that a reversal happened, since only the
        /// host ever calls ReverseOwnDirection() directly — a client's own local ConveyorSegment
        /// must replay the exact same swap so its local direction/markers/next-hop semantics
        /// agree with the host's. A monotonically increasing counter (rather than a bool) means
        /// even a reversal immediately followed by another one still produces two distinct
        /// NetworkVariable writes a client can't miss or coalesce into a no-op.</summary>
        public void ServerNotifyReversed()
        {
            if (!IsServer)
            {
                return;
            }

            ConveyorModuleSyncData data = _data.Value;
            data.ReversalVersion++;
            _data.Value = data;
        }

        /// <summary>Host-only. Pushes this segment's CURRENT LineId (possibly reassigned by
        /// ConveyorLineSplit after a neighboring removal split a chain in two) — the one field
        /// MarkAsPlayerPlaced's own no-op guard would otherwise never let ApplyLocally update
        /// again on an already-known client segment.</summary>
        public void ServerUpdateLineId(string lineId)
        {
            if (!IsServer)
            {
                return;
            }

            ConveyorModuleSyncData data = _data.Value;
            data.LineId = lineId;
            _data.Value = data;
        }

        private static Vector3[] ToArray(IReadOnlyList<Vector3> source)
        {
            if (source == null)
            {
                return System.Array.Empty<Vector3>();
            }

            var array = new Vector3[source.Count];
            for (int i = 0; i < source.Count; i++)
            {
                array[i] = source[i];
            }

            return array;
        }

        /// <summary>Applies the replicated data onto this client's own local ConveyorSegment —
        /// the exact same per-instance setup ConveyorPlacementController.PlaceModule already does
        /// for a HOST-local build, just reading from the network mirror instead of a freshly
        /// computed ConveyorCurveTile.</summary>
        private void ApplyLocally(ConveyorModuleSyncData data)
        {
            if (segment == null)
            {
                return;
            }

            Transform startPointT = transform.Find("StartPoint");
            Transform endPointT = transform.Find("EndPoint");
            if (startPointT != null) startPointT.position = data.Start;
            if (endPointT != null) endPointT.position = data.End;

            Transform beltVisual = transform.Find("BeltVisual");
            if (beltVisual != null && data.CenterlineSamples != null && data.CenterlineSamples.Length >= 2)
            {
                float beltHeight = beltVisual.localScale.y > 0.0001f ? beltVisual.localScale.y : data.ModuleWidth * 0.2f;
                beltVisual.localPosition = Vector3.zero;
                beltVisual.localRotation = Quaternion.identity;
                beltVisual.localScale = Vector3.one;

                Vector3[] localSamples = new Vector3[data.CenterlineSamples.Length];
                for (int i = 0; i < data.CenterlineSamples.Length; i++)
                {
                    localSamples[i] = beltVisual.InverseTransformPoint(data.CenterlineSamples[i]);
                }

                Vector3[] localTangents = null;
                if (data.CenterlineTangents != null && data.CenterlineTangents.Length == data.CenterlineSamples.Length)
                {
                    localTangents = new Vector3[data.CenterlineTangents.Length];
                    for (int i = 0; i < data.CenterlineTangents.Length; i++)
                    {
                        localTangents[i] = beltVisual.InverseTransformDirection(data.CenterlineTangents[i]);
                    }
                }

                Mesh mesh = ConveyorBeltMeshBuilder.Build(localSamples, data.ModuleWidth, beltHeight, localTangents);
                if (mesh != null)
                {
                    MeshFilter filter = beltVisual.GetComponent<MeshFilter>();
                    if (filter != null)
                    {
                        filter.sharedMesh = mesh;
                    }

                    BoxCollider box = beltVisual.GetComponent<BoxCollider>();
                    if (box != null)
                    {
                        float tileLength = Vector3.Distance(data.Start, data.End);
                        box.center = new Vector3(0f, 0f, tileLength * 0.5f);
                        box.size = new Vector3(data.ModuleWidth, beltHeight, tileLength);
                    }
                }
            }

            if (!segment.IsPlayerPlaced)
            {
                segment.MarkAsPlayerPlaced(data.InstanceId.ToString(), data.SourceDefinitionId.ToString(),
                    data.LineId.ToString(), data.PurchaseCost, data.PowerPerMeterKw);
            }
            else if (segment.LineId != data.LineId.ToString())
            {
                // A line split/merge reassigned this already-known segment's LineId — the only
                // field MarkAsPlayerPlaced's own no-op guard would otherwise block from ever
                // updating again.
                segment.AssignSplitLineId(data.LineId.ToString());
            }

            if (ShouldReplayReversal(_lastAppliedReversalVersion, data.ReversalVersion))
            {
                // Replays the exact same pure Transform-reference swap the host's own
                // ConveyorSegment.ReverseOwnDirection() performed — world positions never move,
                // so nothing else about this module's geometry needs to change here.
                segment.ReverseOwnDirection();
            }

            _lastAppliedReversalVersion = data.ReversalVersion;

            ApplyTopologyLocally(data);
        }

        private void ApplyTopologyLocally(ConveyorModuleSyncData data)
        {
            if (!data.HasNextReceiver)
            {
                segment.SetNextReceiver(null);
                return;
            }

            if (data.NextReceiverIsNetworked)
            {
                if (data.NextReceiverNetworkRef.TryGet(out NetworkObject receiverObject))
                {
                    MonoBehaviour receiver = receiverObject.GetComponent<Shiftworks.Machines.MachineController>() as MonoBehaviour
                        ?? receiverObject.GetComponent<OutputStorage>() as MonoBehaviour
                        ?? receiverObject.GetComponent<ConveyorSegment>();
                    segment.SetNextReceiver(receiver);
                }

                return;
            }

            string sceneName = data.NextReceiverSceneName.ToString();
            GameObject sceneObject = !string.IsNullOrEmpty(sceneName) ? GameObject.Find(sceneName) : null;
            segment.SetNextReceiver(sceneObject != null ? sceneObject.GetComponent<ConveyorSegment>() : null);
        }

        public static NetworkConveyorModuleSync FindByInstanceId(string instanceId)
        {
            if (string.IsNullOrEmpty(instanceId))
            {
                return null;
            }

            ByInstanceId.TryGetValue(instanceId, out NetworkConveyorModuleSync result);
            return result;
        }

        /// <summary>(Stage 13D.5) Pure parity check, public so it is directly EditMode-testable
        /// with no NetworkBehaviour/NetworkVariable machinery involved. ReverseOwnDirection() is
        /// a TOGGLE (calling it twice returns to the original state) — so what determines
        /// whether a client must replay it is whether an ODD or EVEN number of real reversals
        /// happened since the last applied version, never the raw version delta itself. The
        /// previous "version != last applied implies replay exactly once" logic was wrong for
        /// TWO real, not merely hypothetical, cases: (1) a late-joining client's OnNetworkSpawn
        /// applies the CURRENT version in one jump from a fresh _lastAppliedReversalVersion = 0
        /// — if the real history was an EVEN number of reversals (net unchanged), the old logic
        /// would still fire one incorrect flip; (2) an ALREADY-connected client if the host
        /// reverses the same line twice within one network tick — NetworkVariable only ships the
        /// latest dirty value per tick, so a single OnValueChanged callback can itself skip an
        /// intermediate version exactly the same way.</summary>
        public static bool ShouldReplayReversal(int lastAppliedVersion, int newVersion) =>
            ((newVersion - lastAppliedVersion) & 1) != 0;
    }

    /// <summary>(Stage 13D.3) The full state one networked conveyor module needs to replicate —
    /// see NetworkConveyorModuleSync's own doc for why this is sent verbatim rather than
    /// recomputed client-side. Manually implements INetworkSerializable (not auto-generated)
    /// so the variable-length CenterlineSamples/Tangents arrays are handled explicitly.</summary>
    public struct ConveyorModuleSyncData : INetworkSerializable
    {
        public Vector3 Start;
        public Vector3 End;
        public FixedString64Bytes InstanceId;
        public FixedString64Bytes OriginalBuildId;
        public FixedString64Bytes LineId;
        public FixedString64Bytes SourceDefinitionId;
        public float PurchaseCost;
        public float PowerPerMeterKw;
        public float ModuleWidth;
        public bool HasNextReceiver;
        public bool NextReceiverIsNetworked;
        public NetworkObjectReference NextReceiverNetworkRef;
        public FixedString64Bytes NextReceiverSceneName;
        public Vector3[] CenterlineSamples;
        public Vector3[] CenterlineTangents;
        public int ReversalVersion;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Start);
            serializer.SerializeValue(ref End);
            serializer.SerializeValue(ref InstanceId);
            serializer.SerializeValue(ref OriginalBuildId);
            serializer.SerializeValue(ref LineId);
            serializer.SerializeValue(ref SourceDefinitionId);
            serializer.SerializeValue(ref PurchaseCost);
            serializer.SerializeValue(ref PowerPerMeterKw);
            serializer.SerializeValue(ref ModuleWidth);
            serializer.SerializeValue(ref ReversalVersion);
            serializer.SerializeValue(ref HasNextReceiver);
            serializer.SerializeValue(ref NextReceiverIsNetworked);
            serializer.SerializeValue(ref NextReceiverNetworkRef);
            serializer.SerializeValue(ref NextReceiverSceneName);

            int sampleCount = CenterlineSamples?.Length ?? 0;
            serializer.SerializeValue(ref sampleCount);
            if (serializer.IsReader)
            {
                CenterlineSamples = new Vector3[sampleCount];
            }

            for (int i = 0; i < sampleCount; i++)
            {
                Vector3 sample = CenterlineSamples[i];
                serializer.SerializeValue(ref sample);
                CenterlineSamples[i] = sample;
            }

            int tangentCount = CenterlineTangents?.Length ?? 0;
            serializer.SerializeValue(ref tangentCount);
            if (serializer.IsReader)
            {
                CenterlineTangents = new Vector3[tangentCount];
            }

            for (int i = 0; i < tangentCount; i++)
            {
                Vector3 tangent = CenterlineTangents[i];
                serializer.SerializeValue(ref tangent);
                CenterlineTangents[i] = tangent;
            }
        }
    }
}
