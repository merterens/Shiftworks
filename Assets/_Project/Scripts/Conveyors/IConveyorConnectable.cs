using System.Collections.Generic;
using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>(Stage 13A) Whether a connection point accepts items (Input) or hands them
    /// out (Output). Two points can only ever connect if their kinds differ — see
    /// ConveyorConnectionPoint.AreCompatible.</summary>
    public enum ConnectionPointKind
    {
        Input,
        Output
    }

    /// <summary>
    /// (Stage 13A) Plain, read-only description of a single point another conveyor piece
    /// could snap to — NOT a MonoBehaviour/component, computed on demand by whoever owns the
    /// point (see IConveyorConnectable) from data that object already has. This is
    /// deliberately a pure data struct so it carries zero behavior and zero serialized
    /// state of its own: nothing to migrate, nothing that can desync from the real object.
    ///
    /// IsConnected: an Output point reports true only when its owner's own existing
    /// IConveyorReceiver reference is actually wired (that is locally knowable). An Input
    /// point used to always report false (nothing let an object discover "who, if anyone,
    /// already targets me" without a scene-wide registry) — Stage 13C's own snap-matching
    /// (ConveyorConnectionFinder.TryFindSnapTarget) never depended on this flag for that
    /// reason, deriving real occupancy itself from every Output's ConnectedTarget instead.
    /// (Stage 13C.6 hotfix) MachineController and OutputStorage now report their real Input
    /// occupancy too, via the same scene-wide derivation
    /// (ConveyorConnectionFinder.IsInputOccupied) — so GetConnectionPoints() itself is a
    /// reliable source now for those two types. ConveyorSegment's own Input.IsConnected is
    /// still conservatively false (out of this fix's scope): treat it as "unknown", not
    /// "definitely free", exactly as before.
    /// </summary>
    public readonly struct ConveyorConnectionPoint
    {
        public string ConnectionId { get; }
        public ConnectionPointKind Kind { get; }
        public Vector3 WorldPosition { get; }
        public Vector3 Direction { get; }
        public bool IsConnected { get; }
        public Object Owner { get; }

        /// <summary>(Stage 13C) For an Output point only — the actual MonoBehaviour its owner's
        /// own receiver field currently resolves to (the same object IsConnected's own null-
        /// check already reads), exposed here so ConveyorConnectionFinder can answer "is THIS
        /// specific Input already fed by someone" without the owner needing any new API: an
        /// Input is occupied exactly when some Output's ConnectedTarget equals the Input's
        /// Owner elsewhere in the scene. Always null for an Input point (an input doesn't
        /// target anything) and for an Output with nothing wired yet.</summary>
        public MonoBehaviour ConnectedTarget { get; }

        public ConveyorConnectionPoint(string connectionId, ConnectionPointKind kind, Vector3 worldPosition,
            Vector3 direction, bool isConnected, Object owner, MonoBehaviour connectedTarget = null)
        {
            ConnectionId = connectionId;
            Kind = kind;
            WorldPosition = worldPosition;
            Direction = direction;
            IsConnected = isConnected;
            Owner = owner;
            ConnectedTarget = connectedTarget;
        }

        /// <summary>Two points can only ever snap together if one is an Input and the other
        /// an Output — an Output can never feed another Output, an Input can never feed
        /// another Input. Distance/facing checks are Stage 13C's job (placement-time), not
        /// this struct's — this is purely the type-compatibility rule.</summary>
        public static bool AreCompatible(ConveyorConnectionPoint a, ConveyorConnectionPoint b) => a.Kind != b.Kind;
    }

    /// <summary>
    /// (Stage 13A) Implemented by anything a conveyor segment could connect to:
    /// ConveyorSegment itself, MachineController, RawMaterialFeeder, OutputStorage. Purely
    /// additive and read-only — it never changes how items actually move (that stays
    /// IConveyorReceiver.TryAccept, completely unchanged) or who production code talks to;
    /// it only exposes WHERE a future placement/snapping tool (Stage 13B/13C) could attach a
    /// new segment. Every implementation computes its points from fields that already exist
    /// today, so old scenes need no migration — see ConveyorConnectionPoint's own doc comment.
    /// </summary>
    public interface IConveyorConnectable
    {
        /// <summary>Returns 0, 1 or 2 points depending on the object (a feeder only ever
        /// offers an Output, a storage bin only ever offers an Input, a segment offers both,
        /// a machine offers both once it has an output spawn point configured).</summary>
        IReadOnlyList<ConveyorConnectionPoint> GetConnectionPoints();
    }
}
