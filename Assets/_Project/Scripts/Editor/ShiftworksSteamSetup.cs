using System.Collections.Generic;
using Netcode.Transports.Facepunch;
using Shiftworks.Multiplayer;
using Unity.Netcode;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Shiftworks.EditorTools
{
    /// <summary>
    /// (Stage 12A / Adım 1) Idempotent editor tooling for an ISOLATED Steam transport test
    /// scene — never opens WorkshopMultiplayer.unity for writing, only AssetDatabase.CopyAsset's
    /// it (same proven technique ShiftworksWorkshopMultiplayerSetup already uses to copy
    /// WorkshopPrototype.unity). The copy keeps every existing system (NetworkPlayer prefab,
    /// every Network*Bridge/Network*Controller, MultiplayerSpawnPoints, all gameplay content)
    /// completely unchanged — the ONLY things this adds are a sibling FacepunchTransport
    /// component on the same NetworkManager GameObject (NetworkConfig.NetworkTransport is
    /// switched to point at it instead of the existing UnityTransport, which stays present but
    /// unused — LAN and Steam can never both be "the" active transport at once, since only one
    /// component can occupy that single reference) and a new Steam-only connection panel. The
    /// existing LAN panel (WorkshopConnectionUICanvas) is deactivated, not deleted, in this copy
    /// only — WorkshopMultiplayer.unity's own LAN flow is untouched and still fully functional.
    /// </summary>
    public static class ShiftworksSteamSetup
    {
        private const string SourceScenePath = "Assets/_Project/Scenes/WorkshopMultiplayer.unity";
        private const string ScenePath = "Assets/_Project/Scenes/WorkshopMultiplayerSteam.unity";

        [MenuItem("Shiftworks/Setup/41. Create WorkshopMultiplayerSteam Scene (Steam Transport Test)")]
        public static void CreateWorkshopMultiplayerSteamSceneMenuItem() => CreateWorkshopMultiplayerSteamScene();

        private static void CreateWorkshopMultiplayerSteamScene()
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(SourceScenePath) == null)
            {
                Debug.LogError("[Shiftworks] Kaynak sahne bulunamadı: " + SourceScenePath +
                    " (önce Aşama 11 kurulum menüleri çalıştırılmış olmalı).");
                return;
            }

            bool freshCopy = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null;
            if (freshCopy)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                    return;
                }

                if (!AssetDatabase.CopyAsset(SourceScenePath, ScenePath))
                {
                    Debug.LogError("[Shiftworks] Sahne kopyalanamadı: " + SourceScenePath + " -> " + ScenePath);
                    return;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Shiftworks] WorkshopMultiplayerSteam sahnesi oluşturuldu (WorkshopMultiplayer'ın kopyası): " + ScenePath);
            }
            else
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    Debug.LogWarning("[Shiftworks] İşlem iptal edildi: açık sahnede kaydedilmemiş değişiklikler vardı.");
                    return;
                }
            }

            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            GameObject networkManagerGo = GameObject.Find("NetworkManager");
            if (networkManagerGo == null)
            {
                Debug.LogError("[Shiftworks] 'NetworkManager' WorkshopMultiplayerSteam'de bulunamadı — kaynak sahne beklenmedik şekilde değişmiş olabilir.");
                return;
            }

            NetworkManager networkManager = networkManagerGo.GetComponent<NetworkManager>();
            if (networkManager == null)
            {
                Debug.LogError("[Shiftworks] 'NetworkManager' GameObject'inde NetworkManager bileşeni yok.");
                return;
            }

            FacepunchTransport facepunchTransport = networkManagerGo.GetComponent<FacepunchTransport>();
            bool transportIsNew = facepunchTransport == null;
            if (transportIsNew)
            {
                facepunchTransport = networkManagerGo.AddComponent<FacepunchTransport>();
                Debug.Log("[Shiftworks] FacepunchTransport bileşeni NetworkManager'a eklendi (mevcut UnityTransport dokunulmadan, kullanılmadan duruyor).");
            }

            // The single most important line in this whole setup: this is what makes Steam the
            // ACTIVE transport for this scene's NetworkManager, without removing the existing
            // UnityTransport component (it simply becomes unreferenced/inert — NGO only ever
            // talks to whichever single component NetworkConfig.NetworkTransport points at).
            networkManager.NetworkConfig.NetworkTransport = facepunchTransport;

            GameObject lanCanvasGo = GameObject.Find("WorkshopConnectionUICanvas");
            if (lanCanvasGo != null && lanCanvasGo.activeSelf)
            {
                lanCanvasGo.SetActive(false);
                Debug.Log("[Shiftworks] Mevcut LAN bağlantı paneli (WorkshopConnectionUICanvas) bu kopyada devre dışı bırakıldı (silinmedi).");
            }

            if (GameObject.Find("SteamConnectionUICanvas") == null)
            {
                BuildSteamConnectionUI(facepunchTransport);
                Debug.Log("[Shiftworks] Steam bağlantı test paneli eklendi.");
            }

            EnsureInBuildSettings();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();

            Debug.Log("[Shiftworks] WorkshopMultiplayerSteam kurulumu tamamlandı: " + ScenePath);
        }

        /// <summary>Added to Build Settings as enabled but deliberately NOT moved to position 0
        /// — WorkshopMultiplayer.unity stays the default boot scene for a normal build, exactly
        /// as Aşama 11 left it. To build a Client .exe for THIS Steam test specifically, the
        /// user needs to temporarily reorder/select it in Build Settings (see the report).</summary>
        private static void EnsureInBuildSettings()
        {
            List<EditorBuildSettingsScene> scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            int existingIndex = scenes.FindIndex(s => s.path == ScenePath);
            if (existingIndex >= 0)
            {
                scenes[existingIndex] = new EditorBuildSettingsScene(ScenePath, true);
            }
            else
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
            }

            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static void BuildSteamConnectionUI(FacepunchTransport transport)
        {
            GameObject canvasGo = new GameObject("SteamConnectionUICanvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            GameObject panelRoot = new GameObject("PanelRoot");
            panelRoot.transform.SetParent(canvasGo.transform, false);
            Image bg = panelRoot.AddComponent<Image>();
            bg.color = new Color(0.08f, 0.1f, 0.08f, 0.9f);
            RectTransform panelRect = panelRoot.GetComponent<RectTransform>();
            Vector2 topLeft = new Vector2(0f, 1f);
            panelRect.anchorMin = topLeft;
            panelRect.anchorMax = topLeft;
            panelRect.pivot = topLeft;
            panelRect.sizeDelta = new Vector2(340f, 380f);
            panelRect.anchoredPosition = new Vector2(20f, -20f);

            Vector2 center = new Vector2(0.5f, 0.5f);

            CreateText(panelRoot.transform, "TitleText", "STEAM TRANSPORT TEST (12A)", 15, TextAnchor.MiddleCenter,
                center, new Vector2(0f, 165f), new Vector2(300f, 26f));

            Text steamIdText = CreateText(panelRoot.transform, "SteamIdText", "Steam ID'niz: -", 14, TextAnchor.MiddleCenter,
                center, new Vector2(0f, 135f), new Vector2(300f, 22f));

            Button initSteamButton = CreateButton(panelRoot.transform, "InitSteamButton", "Steam'i Başlat",
                new Vector2(0f, 100f), new Vector2(300f, 36f));

            CreateText(panelRoot.transform, "TargetLabel", "Hedef Steam ID (Client için — Host'un ID'si):", 12, TextAnchor.MiddleLeft,
                center, new Vector2(0f, 65f), new Vector2(300f, 18f));

            GameObject targetFieldGo = new GameObject("TargetSteamIdInputField");
            targetFieldGo.transform.SetParent(panelRoot.transform, false);
            Image targetBg = targetFieldGo.AddComponent<Image>();
            targetBg.color = Color.white;
            RectTransform targetRect = targetFieldGo.GetComponent<RectTransform>();
            targetRect.anchorMin = center;
            targetRect.anchorMax = center;
            targetRect.pivot = center;
            targetRect.sizeDelta = new Vector2(300f, 30f);
            targetRect.anchoredPosition = new Vector2(0f, 38f);

            GameObject targetTextGo = new GameObject("Text");
            targetTextGo.transform.SetParent(targetFieldGo.transform, false);
            Text targetText = targetTextGo.AddComponent<Text>();
            targetText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            targetText.fontSize = 16;
            targetText.alignment = TextAnchor.MiddleLeft;
            targetText.color = Color.black;
            RectTransform targetTextRect = targetTextGo.GetComponent<RectTransform>();
            targetTextRect.anchorMin = Vector2.zero;
            targetTextRect.anchorMax = Vector2.one;
            targetTextRect.offsetMin = new Vector2(8f, 0f);
            targetTextRect.offsetMax = new Vector2(-8f, 0f);

            InputField targetInputField = targetFieldGo.AddComponent<InputField>();
            targetInputField.textComponent = targetText;
            targetInputField.contentType = InputField.ContentType.IntegerNumber;

            Button hostButton = CreateButton(panelRoot.transform, "HostButton", "Steam Host Başlat",
                new Vector2(0f, -5f), new Vector2(300f, 36f));
            Button clientButton = CreateButton(panelRoot.transform, "ClientButton", "Steam Client Bağlan",
                new Vector2(0f, -50f), new Vector2(300f, 36f));
            Button disconnectButton = CreateButton(panelRoot.transform, "DisconnectButton", "Bağlantıyı Kes",
                new Vector2(0f, -95f), new Vector2(300f, 36f));

            Text statusText = CreateText(panelRoot.transform, "StatusText", "Durum: Önce Steam'i Başlat", 14, TextAnchor.MiddleCenter,
                center, new Vector2(0f, -140f), new Vector2(300f, 40f));

            SteamConnectionUI ui = canvasGo.AddComponent<SteamConnectionUI>();
            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("transport").objectReferenceValue = transport;
            so.FindProperty("initSteamButton").objectReferenceValue = initSteamButton;
            so.FindProperty("steamIdText").objectReferenceValue = steamIdText;
            so.FindProperty("targetSteamIdInputField").objectReferenceValue = targetInputField;
            so.FindProperty("hostButton").objectReferenceValue = hostButton;
            so.FindProperty("clientButton").objectReferenceValue = clientButton;
            so.FindProperty("disconnectButton").objectReferenceValue = disconnectButton;
            so.FindProperty("statusText").objectReferenceValue = statusText;
            so.ApplyModifiedProperties();
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment,
            Vector2 anchor, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            Text text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = content;

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);

            Image image = go.AddComponent<Image>();
            image.color = new Color(0.2f, 0.4f, 0.55f);

            Button button = go.AddComponent<Button>();

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            GameObject labelGo = new GameObject("Label");
            labelGo.transform.SetParent(go.transform, false);
            Text labelText = labelGo.AddComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.fontSize = 15;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Color.white;
            labelText.text = label;

            RectTransform labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.anchoredPosition = Vector2.zero;
            labelRect.sizeDelta = Vector2.zero;

            return button;
        }
    }
}
