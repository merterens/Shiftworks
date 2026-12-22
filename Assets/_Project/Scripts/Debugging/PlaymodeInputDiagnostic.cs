using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace Shiftworks.Debugging
{
    /// <summary>
    /// (Stage 13C otonom kabul testi altyapısı, 2026-12-16) Geçici olarak sahneye eklenip
    /// Update()'te izlenen bir tuşun Keyboard durumunu konsola loglayan tanı bileşeni —
    /// PlaymodeInputSimulator'ın enjekte ettiği olayların oyunun KENDİ Update() döngüsünde ne
    /// zaman/nasıl göründüğünü doğrulamak için. DevelopmentCheats ile aynı desen: sınıf her
    /// zaman var (missing-script riski yok), içeriği #if UNITY_EDITOR içinde, bir Steam/release
    /// build'de tamamen inert. Varsayılan olarak SESSİZ — LogEveryUpdate açılmadan hiçbir log
    /// basmaz, bir sonraki oturumda sahneye eklenip unutulsa bile konsolu kirletmez.
    /// </summary>
    public class PlaymodeInputDiagnostic : MonoBehaviour
    {
#if UNITY_EDITOR
        public bool logEveryUpdate = false;
        public Key watchedKey = Key.E;

        public int UpdateCallCount { get; private set; }

        private void Update()
        {
            UpdateCallCount++;
            if (!logEveryUpdate)
            {
                return;
            }

            var kb = Keyboard.current;
            string kbInfo = kb == null ? "NO_KB" : FormatKeyState(kb[watchedKey]);
            Debug.Log($"[InputDiag] #{UpdateCallCount} frame={Time.frameCount} dt={Time.deltaTime} key={watchedKey} {kbInfo}");
        }

        private static string FormatKeyState(KeyControl key) =>
            $"isPressed={key.isPressed} wasPressed={key.wasPressedThisFrame} wasReleased={key.wasReleasedThisFrame}";
#endif
    }
}
