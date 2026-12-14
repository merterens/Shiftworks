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
    /// IsConnected is intentionally CONSERVATIVE right now: an Output point reports true only
    /// when its owner's own existing IConveyorReceiver reference is actually wired (that is
    /// locally knowable); an Input point always reports false, because nothing today lets an
    /// object discover "who, if anyone, already targets me" without a scene-wide registry —
    /// building that registry is Stage 13C's job (automatic connections), not 13A's. Treat a
    /// false Input.IsConnected as "unknown", not "definitely free".
    /// </summary>
    public readonly struct ConveyorConnectionPoint
    {
        public string ConnectionId { get; }
        public ConnectionPointKind Kind { get; }
        public Vector3 WorldPosition { get; }
        public Vector3 Direction { get; }
        public bool IsConnected { get; }
        public Object Owner { get; }

        public ConveyorConnectionPoint(string connectionId, ConnectionPointKind kind, Vector3 worldPosition,
            Vector3 direction, bool isConnected, Object owner)
        {
            ConnectionId = connectionId;
            Kind = kind;
            WorldPosition = worldPosition;
            Direction = direction;
            IsConnected = isConnected;
            Owner = owner;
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
