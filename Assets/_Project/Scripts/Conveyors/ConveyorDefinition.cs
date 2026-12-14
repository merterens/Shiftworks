using UnityEngine;

namespace Shiftworks.Conveyors
{
    /// <summary>(Stage 13A) The two module shapes the hybrid build system supports at
    /// launch — only same-height horizontal movement (no inclines/verticals, no speed
    /// tiers yet, per the approved design). Corner geometry/rotation math itself is
    /// Stage 13C's job; this enum only lets a definition declare which shape it is.</summary>
    public enum ConveyorModuleType
    {
        Straight,
        Corner90
    }

    /// <summary>
    /// (Stage 13A) Data-only description of one conveyor module type — the conveyor
    /// equivalent of MachineDefinition. Deliberately holds NO runtime state (no occupant, no
    /// position) — a single definition asset is shared by every placed instance of that
    /// type, exactly like MachineDefinition/ItemDefinition/RecipeDefinition already work in
    /// this project. Price/module size/max route length are intentionally plain serialized
    /// fields (not hardcoded constants) so they can be tuned later without touching code —
    /// the user has explicitly not finalized these numbers yet.
    /// </summary>
    [CreateAssetMenu(fileName = "NewConveyorDefinition", menuName = "Shiftworks/Conveyor Definition")]
    public class ConveyorDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string conveyorId;
        [SerializeField] private string displayName;
        [SerializeField] private ConveyorModuleType moduleType = ConveyorModuleType.Straight;

        [Header("Geometry")]
        [SerializeField] private float moduleLength = 2f;
        [SerializeField] private float moduleWidth = 0.6f;

        // (Stage 13A) Local-space (module-pivot-relative) offsets for where this module's
        // own input/output connection points sit — lets a placement preview (13B) compute
        // world-space snap points for a module that hasn't been instantiated yet. For a
        // Straight module these are simply (0,0,0) and (0,0,moduleLength); a Corner90 module
        // will need its own distinct offsets once 13C implements corner geometry — the field
        // exists now so that work doesn't require touching this class again.
        [SerializeField] private Vector3 localInputOffset = Vector3.zero;
        [SerializeField] private Vector3 localOutputOffset = new(0f, 0f, 2f);

        [Header("Economy")]
        [SerializeField] private float costPerUnitLength = 5f;

        [Header("Transport")]
        [SerializeField] private float transportSpeed = 1.5f;

        [Header("Prefabs")]
        [SerializeField] private GameObject modulePrefab;
        // Optional — falls back to modulePrefab itself (same object MachinePlacementController
        // already strips the live-gameplay component off of for its own ghost preview).
        [SerializeField] private GameObject previewPrefab;

        public string ConveyorId => conveyorId;
        public string DisplayName => displayName;
        public ConveyorModuleType ModuleType => moduleType;
        public float ModuleLength => moduleLength;
        public float ModuleWidth => moduleWidth;
        public Vector3 LocalInputOffset => localInputOffset;
        public Vector3 LocalOutputOffset => localOutputOffset;
        public float CostPerUnitLength => costPerUnitLength;
        public float TransportSpeed => transportSpeed;
        public GameObject ModulePrefab => modulePrefab;
        public GameObject PreviewPrefab => previewPrefab != null ? previewPrefab : modulePrefab;

        /// <summary>Total cost for a run of this module type at the given real length —
        /// shared by whatever Stage 13B/13D eventually charges the player, so the formula
        /// only ever lives in one place. Never negative, regardless of a malformed length.</summary>
        public float ComputeCost(float length) => Mathf.Max(0f, length) * Mathf.Max(0f, costPerUnitLength);

        /// <summary>(Stage 13A test/validation hook) True only if every field needed to
        /// actually place and price this module is present and positive — same "fail loud,
        /// once, with the exact reason" shape NetworkEconomyBridge's own ValidateReferences
        /// already uses elsewhere in this project.</summary>
        public bool IsValid(out string reason)
        {
            if (string.IsNullOrWhiteSpace(conveyorId))
            {
                reason = "conveyorId boş olamaz";
                return false;
            }

            if (moduleLength <= 0f)
            {
                reason = "moduleLength pozitif olmalı";
                return false;
            }

            if (moduleWidth <= 0f)
            {
                reason = "moduleWidth pozitif olmalı";
                return false;
            }

            if (costPerUnitLength < 0f)
            {
                reason = "costPerUnitLength negatif olamaz";
                return false;
            }

            if (transportSpeed <= 0f)
            {
                reason = "transportSpeed pozitif olmalı";
                return false;
            }

            if (modulePrefab == null)
            {
                reason = "modulePrefab atanmamış";
                return false;
            }

            reason = "";
            return true;
        }
    }
}
