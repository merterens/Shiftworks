namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 13D.1, EK-5) Extracts the single "may this machine run its own authoritative
    /// simulation step" check that already existed, duplicated, at
    /// ConveyorSegment.CanReverseDirection (`NetworkEconomyBridge.Instance == null ||
    /// bridge.IsServer`) into one shared place — a pure refactor, zero behavior change. A
    /// null NetworkEconomyBridge means single-player (every local action is authoritative by
    /// definition); a non-null one means only the host's own instance may actually mutate
    /// shared state, exactly the same host-authoritative boundary every other system in this
    /// project already uses.
    ///
    /// Stage 13D.1 only introduces this class and a call site or two that were already doing
    /// the equivalent check inline — wiring it into every production-loop guard (conveyor
    /// Update(), machine production ticks, etc.) is Stage 13D.4's job, not this one's; see
    /// docs/STAGE_13D_TECHNICAL_PLAN.md.
    /// </summary>
    public static class SimulationAuthority
    {
        public static bool IsAuthoritative
        {
            get
            {
                NetworkEconomyBridge bridge = NetworkEconomyBridge.Instance;
                return bridge == null || bridge.IsServer;
            }
        }
    }
}
