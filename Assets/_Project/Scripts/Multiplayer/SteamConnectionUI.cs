using System;
using Netcode.Transports.Facepunch;
using Steamworks;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

namespace Shiftworks.Multiplayer
{
    /// <summary>
    /// (Stage 12A / Adım 1) Isolated Steam connection test panel for WorkshopMultiplayerSteam.unity
    /// — the Steam-equivalent of MultiplayerConnectionUI, never touches it or
    /// WorkshopMultiplayer.unity. Covers exactly the scope this step asked for: initialize
    /// Steam (App ID 480, test-only — see steamAppId's own doc comment), show the local Steam
    /// ID so the Host can hand it to whoever tests as Client, and a bare Host/Client/Disconnect
    /// flow over FacepunchTransport. No lobby, no friend invite, no 8-player handling — that is
    /// explicitly 12B/12C's scope, not this step's.
    ///
    /// Steam init is a separate, explicit step (OnInitSteamClicked) rather than lazily happening
    /// inside StartHost/StartClient: FacepunchTransport.Initialize() would otherwise be the
    /// first place SteamClient.Init() runs, which only happens once a Host/Client button is
    /// already clicked — too late to show a clear "Steam could not start" message before the
    /// player commits to a connection attempt. SteamClient.Init() is itself safe to call again
    /// afterward (FacepunchTransport.Initialize() already guards with "if (!SteamClient.IsValid)"
    /// at the pinned commit this project installed), so no double-init risk.
    /// </summary>
    public class SteamConnectionUI : MonoBehaviour
    {
        [SerializeField] private FacepunchTransport transport;
        [SerializeField] private Button initSteamButton;
        [SerializeField] private Text steamIdText;
        [SerializeField] private InputField targetSteamIdInputField;
        [SerializeField] private Button hostButton;
        [SerializeField] private Button clientButton;
        [SerializeField] private Button disconnectButton;
        [SerializeField] private Text statusText;

        // (Stage 12A) 480 = Valve's public "Spacewar" test App ID — deliberately the ONLY
        // value used here. This is explicitly a development/test identifier, never the
        // project's real Steam App ID (Shiftworks has none yet — see docs/PROJECT_STATUS.md's
        // Aşama 12A research note). Replacing this with a real App ID is a conscious decision
        // for later, not something to default to silently.
        [SerializeField] private uint steamAppId = 480;

        [SerializeField] private float transientMessageDuration = 3f;
        [SerializeField] private float clientConnectTimeoutSeconds = 8f;

        private bool _steamInitialized;
        private bool _subscribed;
        private bool _clientConnectAttemptPending;
        private float _clientConnectElapsed;
        private float _transientTimer;

        private void Awake()
        {
            if (initSteamButton != null) initSteamButton.onClick.AddListener(OnInitSteamClicked);
            if (hostButton != null) hostButton.onClick.AddListener(OnHostClicked);
            if (clientButton != null) clientButton.onClick.AddListener(OnClientClicked);
            if (disconnectButton != null) disconnectButton.onClick.AddListener(OnDisconnectClicked);
        }

        private void OnDisable()
        {
            if (!_subscribed || NetworkManager.Singleton == null)
            {
                return;
            }

            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            NetworkManager.Singleton.OnServerStopped -= OnServerStopped;
            _subscribed = false;
        }

        // (Same Stage 11B-proven fix as MultiplayerConnectionUI) Subscribe in Start(), not
        // OnEnable() — NetworkManager.Singleton is only guaranteed assigned by Start() time.
        private void Start()
        {
            if (NetworkManager.Singleton != null && !_subscribed)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
                NetworkManager.Singleton.OnServerStopped += OnServerStopped;
                _subscribed = true;
            }
            else if (NetworkManager.Singleton == null)
            {
                Debug.LogError("[Shiftworks][MP][Steam] NetworkManager.Singleton Start() sırasında hâlâ null.");
            }

            RefreshStatus();
        }

        private void Update()
        {
            if (_clientConnectAttemptPending)
            {
                _clientConnectElapsed += Time.deltaTime;
                if (_clientConnectElapsed >= clientConnectTimeoutSeconds)
                {
                    Debug.Log($"[Shiftworks][MP][Steam] Client bağlantı zaman aşımı ({clientConnectTimeoutSeconds}s).");
                    FailClientConnectAttempt("Host yanıt vermedi");
                }
            }

            if (_transientTimer <= 0f)
            {
                return;
            }

            _transientTimer -= Time.deltaTime;
            if (_transientTimer <= 0f)
            {
                RefreshStatus();
            }
        }

        /// <summary>Explicit, separate step (requirement: Steam init failure must show a
        /// clear error, never silently affect anything else). Safe to click again after a
        /// Disconnect — FacepunchTransport.Shutdown() calls SteamClient.Shutdown(), so every
        /// disconnect genuinely ends the Steam session and a fresh Init is needed before the
        /// next Host/Client attempt; this is flagged to the player instead of hidden.</summary>
        private void OnInitSteamClicked()
        {
            try
            {
                if (!SteamClient.IsValid)
                {
                    SteamClient.Init(steamAppId, false);
                }

                _steamInitialized = SteamClient.IsValid;
            }
            catch (Exception exception)
            {
                _steamInitialized = false;
                Debug.LogError($"[Shiftworks][MP][Steam] Steam başlatılamadı (App ID {steamAppId}): {exception}");
            }

            if (_steamInitialized)
            {
                SteamId localId = SteamClient.SteamId;
                Debug.Log($"[Shiftworks][MP][Steam] Steam başlatıldı. SteamID={localId.Value}, Ad={SteamClient.Name}.");
                if (steamIdText != null)
                {
                    steamIdText.text = $"Steam ID'niz: {localId.Value} ({SteamClient.Name})";
                }

                ShowTransientStatus("Durum: Steam başlatıldı");
            }
            else
            {
                if (steamIdText != null)
                {
                    steamIdText.text = "Steam ID'niz: -";
                }

                ShowTransientStatus("Durum: STEAM BAŞLATILAMADI — Steam istemcisi açık mı? steam_appid.txt=480 proje kökünde mi?");
            }
        }

        private void OnHostClicked()
        {
            if (!_steamInitialized || NetworkManager.Singleton == null || NetworkManager.Singleton.IsListening)
            {
                return;
            }

            _clientConnectAttemptPending = false;
            bool started = NetworkManager.Singleton.StartHost();
            Debug.Log(started
                ? "[Shiftworks][MP][Steam] Steam host başlatma başarılı."
                : "[Shiftworks][MP][Steam] Steam host başlatma BAŞARISIZ (StartHost false döndü).");
            RefreshStatus();
        }

        private void OnClientClicked()
        {
            if (!_steamInitialized || NetworkManager.Singleton == null || NetworkManager.Singleton.IsListening)
            {
                return;
            }

            if (transport == null || targetSteamIdInputField == null
                || !ulong.TryParse(targetSteamIdInputField.text, out ulong targetId) || targetId == 0)
            {
                ShowTransientStatus("Durum: Geçersiz hedef Steam ID (Host'un SteamID64 numarasını girin)");
                return;
            }

            transport.targetSteamId = targetId;
            _clientConnectAttemptPending = true;
            _clientConnectElapsed = 0f;
            Debug.Log($"[Shiftworks][MP][Steam] Client bağlantı isteği gönderiliyor: hedef SteamID={targetId}");
            bool started = NetworkManager.Singleton.StartClient();
            Debug.Log(started
                ? "[Shiftworks][MP][Steam] StartClient çağrıldı, host yanıtı bekleniyor."
                : "[Shiftworks][MP][Steam] Client bağlantı isteği BAŞARISIZ (StartClient false döndü).");
            RefreshStatus();
        }

        private void OnDisconnectClicked()
        {
            if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening)
            {
                return;
            }

            Debug.Log("[Shiftworks][MP][Steam] Bağlantı kullanıcı tarafından kesildi.");
            NetworkManager.Singleton.Shutdown();
            // FacepunchTransport.Shutdown() also calls SteamClient.Shutdown() — the Steam
            // session itself ends here, not just the Netcode connection. Reflected explicitly
            // so the player knows to press "Steam'i Başlat" again before the next attempt.
            _steamInitialized = false;
            if (steamIdText != null)
            {
                steamIdText.text = "Steam ID'niz: -";
            }

            ShowTransientStatus("Durum: Bağlantı kesildi (Steam oturumu da kapandı — tekrar başlatın)");
        }

        private void OnClientConnected(ulong clientId)
        {
            bool isMe = NetworkManager.Singleton != null && clientId == NetworkManager.Singleton.LocalClientId;
            Debug.Log(isMe
                ? "[Shiftworks][MP][Steam] Client bağlandı (bu makine)."
                : $"[Shiftworks][MP][Steam] Başka bir client bağlandı: {clientId}.");
            _clientConnectAttemptPending = false;
            RefreshStatus();
        }

        private void OnClientDisconnected(ulong clientId)
        {
            string reason = NetworkManager.Singleton != null ? NetworkManager.Singleton.DisconnectReason : "";
            Debug.Log($"[Shiftworks][MP][Steam] Client bağlantısı kesildi/reddedildi: clientId={clientId}" +
                (string.IsNullOrEmpty(reason) ? "" : $", sebep: {reason}"));

            if (_clientConnectAttemptPending)
            {
                FailClientConnectAttempt(reason);
                return;
            }

            RefreshStatus();
        }

        private void OnServerStopped(bool wasHost)
        {
            Debug.Log("[Shiftworks][MP][Steam] Sunucu/host durduruldu.");
            RefreshStatus();
        }

        private void FailClientConnectAttempt(string reason)
        {
            _clientConnectAttemptPending = false;
            _clientConnectElapsed = 0f;

            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkManager.Singleton.Shutdown();
            }

            string suffix = string.IsNullOrEmpty(reason) ? "Host bulunamadı/yanıt vermedi" : reason;
            ShowTransientStatus($"Durum: Bağlantı hatası ({suffix})");
        }

        private void ShowTransientStatus(string message)
        {
            _transientTimer = transientMessageDuration;
            if (statusText != null) statusText.text = message;
            UpdateButtonInteractivity();
        }

        private void RefreshStatus()
        {
            if (_transientTimer > 0f)
            {
                return;
            }

            UpdateButtonInteractivity();

            if (statusText == null)
            {
                return;
            }

            NetworkManager manager = NetworkManager.Singleton;
            bool listening = manager != null && manager.IsListening;

            if (!listening)
            {
                statusText.text = _steamInitialized ? "Durum: Steam hazır, bağlı değil" : "Durum: Önce Steam'i Başlat";
                return;
            }

            if (manager.IsHost)
            {
                statusText.text = $"Durum: Steam host aktif ({manager.ConnectedClientsList.Count} istemci bağlı)";
            }
            else if (manager.IsClient)
            {
                statusText.text = manager.IsConnectedClient ? "Durum: Steam client bağlı" : "Durum: Steam client bağlanıyor...";
            }
            else
            {
                statusText.text = "Durum: Sunucu çalışıyor";
            }
        }

        private void UpdateButtonInteractivity()
        {
            NetworkManager manager = NetworkManager.Singleton;
            bool listening = manager != null && manager.IsListening;

            if (initSteamButton != null) initSteamButton.interactable = !listening;
            if (hostButton != null) hostButton.interactable = _steamInitialized && !listening;
            if (clientButton != null) clientButton.interactable = _steamInitialized && !listening;
            if (disconnectButton != null) disconnectButton.interactable = listening;
        }
    }
}
