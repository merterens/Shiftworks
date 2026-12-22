using UnityEngine;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace Shiftworks.Debugging
{
    /// <summary>
    /// (Stage 13C otonom kabul testi altyapısı, 2026-12-16) Unity MCP execute_code üzerinden
    /// çağrılan, gerçek donanım olmadan Input System'in Keyboard/Mouse CİHAZLARINA gerçek
    /// durum olayları (state event) enjekte eden yardımcı — PlayerInteractor/
    /// FirstPersonController/ConveyorPlacementController bunu KENDİ Update() döngülerinde,
    /// gerçek donanımdan gelmiş gibi okur (Keyboard.current.eKey.wasPressedThisFrame vb.).
    /// Hiçbir oyun metodunu reflection ile DOĞRUDAN çağırmaz — sadece cihaz durumunu değiştirir.
    /// Tamamen #if UNITY_EDITOR içinde: bir Steam/release build'de içeriği boş kalır, DevelopmentCheats
    /// ile aynı desen (Debugging/ klasöründe, MonoBehaviour değil statik yardımcı olduğu için
    /// AddComponent gerekmiyor, Editor/ klasöründeki bir MonoBehaviour'ın aksine runtime'da
    /// doğrudan tip olarak çağrılabiliyor).
    /// </summary>
    public static class PlaymodeInputSimulator
    {
#if UNITY_EDITOR
        public static void SetKey(Key key, bool pressed)
        {
            var kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            KeyboardState state = pressed ? new KeyboardState(key) : new KeyboardState();
            InputSystem.QueueStateEvent(kb, state);
        }

        public static void ReleaseAllKeys()
        {
            var kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            InputSystem.QueueStateEvent(kb, new KeyboardState());
        }

        public static void SetMouseButton(MouseButton button, bool pressed)
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            MouseState state = new MouseState
            {
                position = mouse.position.ReadValue(),
                buttons = pressed ? (ushort)(1 << (int)button) : (ushort)0
            };
            InputSystem.QueueStateEvent(mouse, state);
        }

        public static void MoveMouseDelta(Vector2 delta)
        {
            var mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            MouseState state = new MouseState
            {
                position = mouse.position.ReadValue(),
                delta = delta
            };
            InputSystem.QueueStateEvent(mouse, state);
        }

        /// <summary>Advances exactly one deterministic Editor frame (EditorApplication.Step)
        /// so a just-queued state event has a well-defined Update() cycle to be observed in —
        /// this project's Unity Editor window does not have OS focus during MCP-driven
        /// sessions, so Play Mode does not tick on its own wall-clock time.</summary>
        public static void StepOneFrame()
        {
            UnityEditor.EditorApplication.Step();
        }

        public static void StepFrames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                UnityEditor.EditorApplication.Step();
            }
        }
#endif
    }
}
