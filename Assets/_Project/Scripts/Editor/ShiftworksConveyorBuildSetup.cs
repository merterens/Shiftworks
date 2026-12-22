using System.IO;
using Shiftworks.Conveyors;
using Shiftworks.Economy;
using Shiftworks.Multiplayer;
using Shiftworks.Player;
using Shiftworks.UI;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shiftworks.EditorTools
{
    /// <summary>
    /// Idempotent editor tooling for Stage 13B: creates the first player-placeable
    /// ConveyorDefinition + its straight module prefab and a purely-visual corner prefab,
    /// adds ConveyorPlacementController to the existing Player prefab in-place (mirrors
    /// ShiftworksMachineShopSetup.UpdatePlayerPrefabForPlacement exactly), and adds a
    /// ConveyorShopTerminal to the existing WorkshopPrototype scene next to the machine shop
    /// terminals. Never recreates the scene/Player prefab, never touches the Stage 13A data
    /// model classes or the existing starter conveyors.
    /// </summary>
    public static class ShiftworksConveyorBuildSetup
    {
        private const string ConveyorDataFolder = "Assets/_Project/Data/Conveyors";
        private const string DefinitionPath = ConveyorDataFolder + "/StraightConveyorDefinition.asset";
        private const string PrefabFolder = "Assets/_Project/Prefabs/Conveyors";
        private const string StraightPrefabPath = PrefabFolder + "/ConveyorModule_Straight.prefab";
        private const string CornerPrefabPath = PrefabFolder + "/ConveyorModule_CornerVisual.prefab";
        private const string PlayerPrefabPath = "Assets/_Project/Prefabs/Player/Player.prefab";
        private const string ScenePath = "Assets/_Project/Scenes/WorkshopPrototype.unity";
        private const string MaterialsFolder = "Assets/_Project/Materials";

        private const float ModuleLength = 2f;
        private const float ModuleWidth = 0.6f;

        [MenuItem("Shiftworks/Setup/42. Create Conveyor Module Prefabs And Definition")]
        public static void CreateDefinitionMenuItem() => CreateModulePrefabsAndDefinition();

        [MenuItem("Shiftworks/Setup/43. Update Player Prefab (Conveyor Placement)")]
        public static void UpdatePlayerPrefabMenuItem() => UpdatePlayerPrefabForConveyorPlacement();

        [MenuItem("Shiftworks/Setup/44. Add Conveyor Shop Terminal To Scene")]
        public static void AddTerminalMenuItem() => AddConveyorShopTerminalToScene();

        [MenuItem("Shiftworks/Setup/45. Add Conveyor Direction-Reversal Interaction (13C.3)")]
        public static void AddDirectionReversalInteractionMenuItem() => AddDirectionReversalInteraction();

        [MenuItem("Shiftworks/Setup/46. Update Player Prefab (Conveyor Removal — 13D.1)")]
        public static void UpdatePlayerPrefabForRemovalMenuItem() => UpdatePlayerPrefabForConveyorRemoval();

        [MenuItem("Shiftworks/Setup/47. Add Network Sync To Conveyor Module Prefab (13D.3)")]
        public static void AddNetworkSyncToConveyorModulePrefabMenuItem() => AddNetworkSyncToConveyorModulePrefab();

        [MenuItem("Shiftworks/Setup/48. Add Network Conveyor Build Bridge To Multiplayer Scenes (13D.3)")]
        public static void AddNetworkConveyorBuildBridgeMenuItem() => AddNetworkConveyorBuildBridgeToScenes();

        [MenuItem("Shiftworks/Setup/49. Add Network Raw Material Feeder Sync To Multiplayer Scenes (13D.4)")]
        public static void AddNetworkRawMaterialFeederSyncMenuItem() => AddNetworkRawMaterialFeederSyncToScenes();

        [MenuItem("Shiftworks/Setup/Apply Conveyor Build System (13B)")]
        public static void ApplyAll()
        {
            CreateModulePrefabsAndDefinition();
            UpdatePlayerPrefabForConveyorPlacement();
            AddConveyorShopTerminalToScene();
            AddDirectionReversalInteraction();
        }

        private static void CreateModulePrefabsAndDefinition()
        {
            Directory.CreateDirectory(ConveyorDataFolder);
            Directory.CreateDirectory(PrefabFolder);

            Material beltMat = GetOrCreateMaterial("M_Conveyor", new Color(0.25f, 0.25f, 0.28f));
            Material markerMat = GetOrCreateMaterial("M_ConveyorMarker", new Color(0.9f, 0.75f, 0.1f));

            GameObject straightPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StraightPrefabPath);
            if (straightPrefab == null)
            {
                straightPrefab = BuildStraightModulePrefab(beltMat, markerMat);
            }

            GameObject cornerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CornerPrefabPath);
            if (cornerPrefab == null)
            {
                cornerPrefab = BuildCornerVisualPrefab(beltMat);
            }

            if (AssetDatabase.LoadAssetAtPath<ConveyorDefinition>(DefinitionPath) == null)
            {
                ConveyorDefinition definition = ScriptableObject.CreateInstance<ConveyorDefinition>();
                SerializedObject so = new SerializedObject(definition);
                so.FindProperty("conveyorId").stringValue = "straight_conveyor";
                so.FindProperty("displayName").stringValue = "Standart Konveyör";
                so.FindProperty("moduleType").enumValueIndex = (int)ConveyorModuleType.Straight;
                so.FindProperty("moduleLength").floatValue = ModuleLength;
                so.FindProperty("moduleWidth").floatValue = ModuleWidth;
                so.FindProperty("localInputOffset").vector3Value = Vector3.zero;
                so.FindProperty("localOutputOffset").vector3Value = new Vector3(0f, 0f, ModuleLength);
                so.FindProperty("costPerUnitLength").floatValue = 5f;
                so.FindProperty("transportSpeed").floatValue = 1.5f;
                so.FindProperty("modulePrefab").objectReferenceValue = straightPrefab;
                so.ApplyModifiedProperties();

                if (!definition.IsValid(out string reason))
                {
                    Debug.LogError($"[Shiftworks] StraightConveyorDefinition geçersiz oluşturuldu: {reason}");
                }

                AssetDatabase.CreateAsset(definition, DefinitionPath);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[Shiftworks] Konveyör modül prefabları ve StraightConveyorDefinition hazır.");
        }

        private static GameObject BuildStraightModulePrefab(Material beltMat, Material markerMat)
        {
            GameObject root = new GameObject("ConveyorModule_Straight");

            GameObject startGo = new GameObject("StartPoint");
            startGo.transform.SetParent(root.transform, false);
            startGo.transform.localPosition = Vector3.zero;

            GameObject endGo = new GameObject("EndPoint");
            endGo.transform.SetParent(root.transform, false);
            endGo.transform.localPosition = new Vector3(0f, 0f, ModuleLength);

            GameObject beltVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beltVisual.name = "BeltVisual";
            beltVisual.transform.SetParent(root.transform, false);
            beltVisual.transform.localPosition = new Vector3(0f, 0f, ModuleLength / 2f);
            beltVisual.transform.localScale = new Vector3(ModuleWidth, 0.1f, ModuleLength);
            beltVisual.GetComponent<Renderer>().sharedMaterial = beltMat;

            Transform[] markers = new Transform[2];
            for (int i = 0; i < markers.Length; i++)
            {
                GameObject markerGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                markerGo.name = $"Marker_{i + 1}";
                markerGo.transform.SetParent(root.transform, false);
                markerGo.transform.localScale = new Vector3(0.12f, 0.03f, 0.12f);
                markerGo.transform.localPosition =
                    Vector3.Lerp(Vector3.zero, new Vector3(0f, 0f, ModuleLength), i / (float)markers.Length) + Vector3.up * 0.06f;
                Object.DestroyImmediate(markerGo.GetComponent<Collider>());
                markerGo.GetComponent<Renderer>().sharedMaterial = markerMat;
                markers[i] = markerGo.transform;
            }

            ConveyorSegment segment = root.AddComponent<ConveyorSegment>();
            SerializedObject so = new SerializedObject(segment);
            so.FindProperty("startPoint").objectReferenceValue = startGo.transform;
            so.FindProperty("endPoint").objectReferenceValue = endGo.transform;
            so.FindProperty("speed").floatValue = 1.5f;
            // nextReceiverBehaviour intentionally left unset — chained at runtime per
            // placement by ConveyorPlacementController via ConveyorSegment.SetNextReceiver.

            SerializedProperty markersProp = so.FindProperty("beltMarkers");
            markersProp.arraySize = markers.Length;
            for (int i = 0; i < markers.Length; i++)
            {
                markersProp.GetArrayElementAtIndex(i).objectReferenceValue = markers[i];
            }

            so.ApplyModifiedProperties();

            GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(root, StraightPrefabPath);
            Object.DestroyImmediate(root);
            return prefabAsset;
        }

        private static GameObject BuildCornerVisualPrefab(Material beltMat)
        {
            GameObject corner = GameObject.CreatePrimitive(PrimitiveType.Cube);
            corner.name = "ConveyorModule_CornerVisual";
            corner.transform.localScale = new Vector3(ModuleWidth, 0.1f, ModuleWidth);
            corner.GetComponent<Renderer>().sharedMaterial = beltMat;

            GameObject prefabAsset = PrefabUtility.SaveAsPrefabAsset(corner, CornerPrefabPath);
            Object.DestroyImmediate(corner);
            return prefabAsset;
        }

        private static void UpdatePlayerPrefabForConveyorPlacement()
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (prefabAsset == null)
            {
                Debug.LogError($"[Shiftworks] Player prefab bulunamadı: {PlayerPrefabPath}");
                return;
            }

            Material validMat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsFolder}/M_PlacementValid.mat");
            Material invalidMat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsFolder}/M_PlacementInvalid.mat");
            GameObject cornerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CornerPrefabPath);

            if (validMat == null || invalidMat == null)
            {
                Debug.LogError("[Shiftworks] Önizleme materyalleri bulunamadı. Önce '12. Create Machine Definition And Prefab' çalıştırın.");
                return;
            }

            if (cornerPrefab == null)
            {
                Debug.LogError("[Shiftworks] Köşe görsel prefabı bulunamadı. Önce '42. Create Conveyor Module Prefabs And Definition' çalıştırın.");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                Transform cameraPivot = root.transform.Find("CameraPivot");
                Transform cameraTransform = cameraPivot != null ? cameraPivot.Find("PlayerCamera") : null;
                if (cameraTransform == null)
                {
                    Debug.LogError("[Shiftworks] Player prefabında CameraPivot/PlayerCamera bulunamadı, güncelleme atlandı.");
                    return;
                }

                Transform canvasTransform = root.transform.Find("InteractionPromptCanvas");
                InteractionPromptUI promptUi = canvasTransform != null ? canvasTransform.GetComponent<InteractionPromptUI>() : null;

                ConveyorPlacementController placement = root.GetComponent<ConveyorPlacementController>();
                if (placement == null)
                {
                    placement = root.AddComponent<ConveyorPlacementController>();
                }

                SerializedObject so = new SerializedObject(placement);
                so.FindProperty("cameraTransform").objectReferenceValue = cameraTransform;
                so.FindProperty("promptUI").objectReferenceValue = promptUi;
                so.FindProperty("validPreviewMaterial").objectReferenceValue = validMat;
                so.FindProperty("invalidPreviewMaterial").objectReferenceValue = invalidMat;
                so.FindProperty("cornerVisualPrefab").objectReferenceValue = cornerPrefab;
                so.ApplyModifiedProperties();

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
                Debug.Log("[Shiftworks] Player prefab konveyör inşa sistemiyle güncellendi.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>(Stage 13D.1) Same idempotent shape as UpdatePlayerPrefabForConveyorPlacement
        /// right above — adds ConveyorRemovalController to the existing Player prefab
        /// in-place and wires its camera/prompt references, never touching anything the
        /// placement/reversal setup already wired. Deliberately its own menu item, not folded
        /// into ApplyAll (which is scoped to Stage 13B) or any other existing batch action.</summary>
        private static void UpdatePlayerPrefabForConveyorRemoval()
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
            if (prefabAsset == null)
            {
                Debug.LogError($"[Shiftworks] Player prefab bulunamadı: {PlayerPrefabPath}");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
            try
            {
                Transform cameraPivot = root.transform.Find("CameraPivot");
                Transform cameraTransform = cameraPivot != null ? cameraPivot.Find("PlayerCamera") : null;
                if (cameraTransform == null)
                {
                    Debug.LogError("[Shiftworks] Player prefabında CameraPivot/PlayerCamera bulunamadı, güncelleme atlandı.");
                    return;
                }

                Transform canvasTransform = root.transform.Find("InteractionPromptCanvas");
                InteractionPromptUI promptUi = canvasTransform != null ? canvasTransform.GetComponent<InteractionPromptUI>() : null;

                ConveyorRemovalController removal = root.GetComponent<ConveyorRemovalController>();
                if (removal == null)
                {
                    removal = root.AddComponent<ConveyorRemovalController>();
                }

                SerializedObject so = new SerializedObject(removal);
                so.FindProperty("cameraTransform").objectReferenceValue = cameraTransform;
                so.FindProperty("promptUI").objectReferenceValue = promptUi;
                so.ApplyModifiedProperties();

                PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
                Debug.Log("[Shiftworks] Player prefab konveyör sökme sistemiyle güncellendi.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        /// <summary>(Stage 13D.3) Adds NetworkObject + NetworkConveyorModuleSync to the single
        /// real build-time module prefab (ConveyorModule_Straight — the only prefab
        /// ConveyorDefinition.ModulePrefab actually points at; ConveyorModule_CornerVisual is
        /// purely a visual-only asset never instantiated by BuildChain/PlaceModule, so it is
        /// deliberately left untouched here). Harmless for single-player: an unspawned
        /// NetworkObject sitting on a GameObject that NetworkManager.StartHost() is never
        /// called against in single-player is simply inert, exactly like every machine prefab's
        /// own NetworkObject already is outside multiplayer (Stage 11's same precedent). Also
        /// registers the prefab into the shared MultiplayerNetworkPrefabs list so a host can
        /// actually NetworkObject.Spawn() a freshly built instance at runtime — the same list
        /// ShiftworksMultiplayerEconomySetup's own machine prefabs already share.</summary>
        private static void AddNetworkSyncToConveyorModulePrefab()
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(StraightPrefabPath);
            if (prefabAsset == null)
            {
                Debug.LogError($"[Shiftworks] Konveyör modül prefabı bulunamadı: {StraightPrefabPath} (önce '42' çalıştırılmış olmalı).");
                return;
            }

            GameObject root = PrefabUtility.LoadPrefabContents(StraightPrefabPath);
            try
            {
                NetworkObject networkObject = root.GetComponent<NetworkObject>();
                bool addedNetworkObject = networkObject == null;
                if (networkObject == null)
                {
                    networkObject = root.AddComponent<NetworkObject>();
                }

                ConveyorSegment segment = root.GetComponent<ConveyorSegment>();
                if (segment == null)
                {
                    Debug.LogError("[Shiftworks] Konveyör modül prefabında ConveyorSegment yok — kurulum atlandı.");
                    return;
                }

                NetworkConveyorModuleSync sync = root.GetComponent<NetworkConveyorModuleSync>();
                bool addedSync = sync == null;
                if (sync == null)
                {
                    sync = root.AddComponent<NetworkConveyorModuleSync>();
                }

                SerializedObject so = new SerializedObject(sync);
                so.FindProperty("segment").objectReferenceValue = segment;
                so.ApplyModifiedProperties();

                PrefabUtility.SaveAsPrefabAsset(root, StraightPrefabPath);
                Debug.Log(addedNetworkObject || addedSync
                    ? "[Shiftworks] Konveyör modül prefabına NetworkObject + NetworkConveyorModuleSync eklendi."
                    : "[Shiftworks] Konveyör modül prefabı zaten ağ senkronizasyonuna sahipti — referans güncellendi.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }

            RegisterConveyorPrefabInNetworkPrefabsList();
        }

        private const string NetworkDataFolder = "Assets/_Project/Data/Multiplayer";
        private const string NetworkPrefabsListPath = NetworkDataFolder + "/MultiplayerNetworkPrefabs.asset";

        /// <summary>Shares the exact same NetworkPrefabsList asset
        /// ShiftworksMultiplayerEconomySetup's machine prefabs already register into — one list,
        /// added to NetworkManager's config once there, every networked prefab in the project
        /// listed inside it.</summary>
        private static void RegisterConveyorPrefabInNetworkPrefabsList()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(StraightPrefabPath);
            if (prefab == null)
            {
                return;
            }

            NetworkPrefabsList list = AssetDatabase.LoadAssetAtPath<NetworkPrefabsList>(NetworkPrefabsListPath);
            if (list == null)
            {
                Directory.CreateDirectory(NetworkDataFolder);
                list = ScriptableObject.CreateInstance<NetworkPrefabsList>();
                AssetDatabase.CreateAsset(list, NetworkPrefabsListPath);
            }

            if (!list.Contains(prefab))
            {
                list.Add(new NetworkPrefab { Prefab = prefab });
            }

            EditorUtility.SetDirty(list);
            AssetDatabase.SaveAssets();

            // The list asset itself now contains the prefab — but a scene's own NetworkManager
            // only actually uses a list once that list is added to its own Prefabs.
            // NetworkPrefabsLists. Both multiplayer scenes need this, hence doing it for each
            // here rather than inside AddNetworkSyncToConveyorModulePrefab (which only touches
            // the prefab asset, no scene).
            AddListToSceneNetworkManager("Assets/_Project/Scenes/WorkshopMultiplayer.unity", list);
            AddListToSceneNetworkManager("Assets/_Project/Scenes/WorkshopMultiplayerSteam.unity", list);
        }

        private static void AddListToSceneNetworkManager(string scenePath, NetworkPrefabsList list)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            GameObject networkManagerGo = GameObject.Find("NetworkManager");
            NetworkManager networkManager = networkManagerGo != null ? networkManagerGo.GetComponent<NetworkManager>() : null;
            if (networkManager == null)
            {
                Debug.LogWarning($"[Shiftworks] '{scenePath}' içinde NetworkManager bulunamadı — konveyör prefab listesi eklenemedi.");
                return;
            }

            if (!networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists.Contains(list))
            {
                networkManager.NetworkConfig.Prefabs.NetworkPrefabsLists.Add(list);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }

        /// <summary>(Stage 13D.3) Adds a single, scene-placed NetworkConveyorBuildBridge to both
        /// multiplayer scenes — same "its own GameObject, not NetworkManager's; an in-scene
        /// NetworkObject spawns automatically via NetworkManager's own start sweep" pattern
        /// ShiftworksMultiplayerEconomySetup.AddNetworkEconomyBridgeToScene already established
        /// for NetworkEconomyBridge. Re-wires references unconditionally on every run so a
        /// bridge already in the scene still picks up any newly added field.</summary>
        private static void AddNetworkConveyorBuildBridgeToScenes()
        {
            AddNetworkConveyorBuildBridgeToScene("Assets/_Project/Scenes/WorkshopMultiplayer.unity");
            AddNetworkConveyorBuildBridgeToScene("Assets/_Project/Scenes/WorkshopMultiplayerSteam.unity");
        }

        private static void AddNetworkConveyorBuildBridgeToScene(string scenePath)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            {
                Debug.LogWarning($"[Shiftworks] '{scenePath}' bulunamadı — atlandı.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            GameObject networkManagerGo = GameObject.Find("NetworkManager");
            if (networkManagerGo == null || networkManagerGo.GetComponent<NetworkManager>() == null)
            {
                Debug.LogError($"[Shiftworks] '{scenePath}' içinde NetworkManager yok — önce '30' çalıştırılmış olmalı.");
                return;
            }

            GameObject economyGo = GameObject.Find("EconomyManager");
            EconomyManager economy = economyGo != null ? economyGo.GetComponent<EconomyManager>() : null;
            if (economy == null)
            {
                Debug.LogError($"[Shiftworks] '{scenePath}' içinde EconomyManager bulunamadı (önce Aşama 5/10/11 kurulumları çalıştırılmış olmalı).");
                return;
            }

            // (Stage 13D.3) WorkshopMultiplayer.unity/WorkshopMultiplayerSteam.unity were both
            // copied from WorkshopPrototype.unity BEFORE Stage 13A/13B ever added a
            // ConveyorShopTerminal there — confirmed live via Unity MCP scene inspection, the
            // multiplayer scenes genuinely have none today, so conveyor building was never
            // actually reachable in multiplayer until this terminal exists. Created here (same
            // construction AddConveyorShopTerminalToScene already uses for the single-player
            // scene) rather than editing that single-player-scene-hardcoded method.
            GameObject terminalGo = GameObject.Find("ConveyorShopTerminal");
            ConveyorShopTerminal terminal = terminalGo != null ? terminalGo.GetComponent<ConveyorShopTerminal>() : null;
            if (terminal == null)
            {
                ConveyorDefinition definition = AssetDatabase.LoadAssetAtPath<ConveyorDefinition>(DefinitionPath);
                if (definition == null)
                {
                    Debug.LogError($"[Shiftworks] '{scenePath}': StraightConveyorDefinition bulunamadı (önce '42' çalıştırılmış olmalı).");
                    return;
                }

                Material terminalMat = GetOrCreateMaterial("M_ConveyorShopTerminal", new Color(0.2f, 0.55f, 0.3f));
                terminalGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                terminalGo.name = "ConveyorShopTerminal";
                terminalGo.transform.position = new Vector3(0f, 0.75f, -6.5f);
                terminalGo.transform.localScale = new Vector3(0.6f, 1.5f, 0.3f);
                terminalGo.GetComponent<Renderer>().sharedMaterial = terminalMat;

                terminal = terminalGo.AddComponent<ConveyorShopTerminal>();
                SerializedObject terminalSo = new SerializedObject(terminal);
                terminalSo.FindProperty("conveyorDefinition").objectReferenceValue = definition;
                terminalSo.FindProperty("economyManager").objectReferenceValue = economy;
                terminalSo.ApplyModifiedProperties();
                Debug.Log($"[Shiftworks] Konveyör inşa terminali '{scenePath}' sahnesine eklendi.");
            }

            GameObject bridgeGo = GameObject.Find("NetworkConveyorBuildBridge");
            bool bridgeIsNew = bridgeGo == null;
            if (bridgeIsNew)
            {
                bridgeGo = new GameObject("NetworkConveyorBuildBridge");
                bridgeGo.AddComponent<NetworkObject>();
            }

            NetworkConveyorBuildBridge bridge = bridgeGo.GetComponent<NetworkConveyorBuildBridge>();
            if (bridge == null)
            {
                bridge = bridgeGo.AddComponent<NetworkConveyorBuildBridge>();
            }

            SerializedObject bridgeSo = new SerializedObject(bridge);
            bridgeSo.FindProperty("economyManager").objectReferenceValue = economy;
            bridgeSo.FindProperty("shopTerminal").objectReferenceValue = terminal;
            bridgeSo.ApplyModifiedProperties();

            Debug.Log(bridgeIsNew
                ? $"[Shiftworks] NetworkConveyorBuildBridge '{scenePath}' sahnesine eklendi."
                : $"[Shiftworks] NetworkConveyorBuildBridge zaten '{scenePath}' sahnesindeydi — referanslar güncellendi.");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        /// <summary>(Stage 13D.4) Every RawMaterialFeeder in the scene (FindObjectsByType, not a
        /// single hardcoded name — this scene has exactly one today, but nothing here assumes
        /// that stays true) gets a NetworkObject + NetworkRawMaterialFeederSync so the host's
        /// own spawned raw materials become visible to every client (see
        /// NetworkRawMaterialFeederSync's own doc comment) — before this, a raw material was
        /// never NetworkObject.Spawn'd at all. Same idempotent, both-scenes pattern as '48'.</summary>
        private static void AddNetworkRawMaterialFeederSyncToScenes()
        {
            AddNetworkRawMaterialFeederSyncToScene("Assets/_Project/Scenes/WorkshopMultiplayer.unity");
            AddNetworkRawMaterialFeederSyncToScene("Assets/_Project/Scenes/WorkshopMultiplayerSteam.unity");
        }

        private static void AddNetworkRawMaterialFeederSyncToScene(string scenePath)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null)
            {
                Debug.LogWarning($"[Shiftworks] '{scenePath}' bulunamadı — atlandı.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            RawMaterialFeeder[] feeders = Object.FindObjectsByType<RawMaterialFeeder>(FindObjectsSortMode.None);
            if (feeders.Length == 0)
            {
                Debug.LogWarning($"[Shiftworks] '{scenePath}' içinde RawMaterialFeeder bulunamadı — atlandı.");
                return;
            }

            int addedCount = 0;
            foreach (RawMaterialFeeder feeder in feeders)
            {
                GameObject feederGo = feeder.gameObject;
                if (feederGo.GetComponent<NetworkRawMaterialFeederSync>() != null)
                {
                    continue;
                }

                if (feederGo.GetComponent<NetworkObject>() == null)
                {
                    feederGo.AddComponent<NetworkObject>();
                }

                NetworkRawMaterialFeederSync sync = feederGo.AddComponent<NetworkRawMaterialFeederSync>();
                SerializedObject syncSo = new SerializedObject(sync);
                syncSo.FindProperty("feeder").objectReferenceValue = feeder;
                syncSo.ApplyModifiedProperties();
                addedCount++;
            }

            Debug.Log(addedCount > 0
                ? $"[Shiftworks] '{scenePath}': {addedCount} RawMaterialFeeder'a host-authoritative ağ senkronizasyonu eklendi."
                : $"[Shiftworks] '{scenePath}': tüm RawMaterialFeeder'larda ağ senkronizasyonu zaten vardı, dokunulmadı.");

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
        }

        private static void AddConveyorShopTerminalToScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            if (GameObject.Find("ConveyorShopTerminal") != null)
            {
                Debug.Log("[Shiftworks] Konveyör inşa terminali zaten sahnede var, dokunulmadı.");
                return;
            }

            GameObject economyGo = GameObject.Find("EconomyManager");
            EconomyManager economy = economyGo != null ? economyGo.GetComponent<EconomyManager>() : null;
            ConveyorDefinition definition = AssetDatabase.LoadAssetAtPath<ConveyorDefinition>(DefinitionPath);
            if (economy == null || definition == null)
            {
                Debug.LogError("[Shiftworks] EconomyManager veya StraightConveyorDefinition bulunamadı. Önce Aşama 5 ve '42. Create Conveyor Module Prefabs And Definition' çalıştırılmalı.");
                return;
            }

            Material terminalMat = GetOrCreateMaterial("M_ConveyorShopTerminal", new Color(0.2f, 0.55f, 0.3f));
            GameObject terminalGo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            terminalGo.name = "ConveyorShopTerminal";
            terminalGo.transform.position = new Vector3(0f, 0.75f, -6.5f);
            terminalGo.transform.localScale = new Vector3(0.6f, 1.5f, 0.3f);
            terminalGo.GetComponent<Renderer>().sharedMaterial = terminalMat;

            ConveyorShopTerminal terminal = terminalGo.AddComponent<ConveyorShopTerminal>();
            SerializedObject terminalSo = new SerializedObject(terminal);
            terminalSo.FindProperty("conveyorDefinition").objectReferenceValue = definition;
            terminalSo.FindProperty("economyManager").objectReferenceValue = economy;
            terminalSo.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Shiftworks] Konveyör inşa terminali sahneye eklendi (WorkshopPrototype.unity).");
        }

        /// <summary>(Stage 13C.3) Idempotent — adds ConveyorSegmentInteractionForwarder to
        /// the straight module's BeltVisual child (where its raycastable Collider actually
        /// lives, see that class's own doc comment) if it isn't there already. Never touches
        /// the existing Collider/mesh/material, never creates a new child.</summary>
        private static void AddDirectionReversalInteraction()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(StraightPrefabPath);
            try
            {
                Transform beltVisual = root.transform.Find("BeltVisual");
                if (beltVisual == null)
                {
                    Debug.LogError("[Shiftworks] ConveyorModule_Straight içinde 'BeltVisual' bulunamadı, yön değiştirme etkileşimi eklenemedi.");
                    return;
                }

                if (beltVisual.GetComponent<ConveyorSegmentInteractionForwarder>() != null)
                {
                    Debug.Log("[Shiftworks] Konveyör yön değiştirme etkileşimi zaten eklenmiş, dokunulmadı.");
                    return;
                }

                beltVisual.gameObject.AddComponent<ConveyorSegmentInteractionForwarder>();
                PrefabUtility.SaveAsPrefabAsset(root, StraightPrefabPath);
                Debug.Log("[Shiftworks] Konveyör yön değiştirme etkileşimi (E tuşu) ConveyorModule_Straight'e eklendi.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static Material GetOrCreateMaterial(string name, Color color)
        {
            string path = $"{MaterialsFolder}/{name}.mat";
            Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                return existing;
            }

            Material material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = color };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
