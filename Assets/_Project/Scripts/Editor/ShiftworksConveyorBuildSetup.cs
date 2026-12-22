using System.IO;
using Shiftworks.Conveyors;
using Shiftworks.Economy;
using Shiftworks.Player;
using Shiftworks.UI;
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
