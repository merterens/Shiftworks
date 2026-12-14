using System.Reflection;

namespace Shiftworks.Tests.EditMode
{
    /// <summary>(Stage 13.0/13A) Shared EditMode test helper — sets a private/serialized
    /// field via plain reflection instead of SerializedObject, since these are transient,
    /// never-saved test GameObjects (SerializedObject is for persisted assets/scene
    /// objects, not needed here and noticeably slower per call).</summary>
    internal static class TestUtils
    {
        public static void SetPrivateField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance)
                ?? target.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);

            if (field == null)
            {
                throw new System.MissingFieldException(target.GetType().FullName, fieldName);
            }

            field.SetValue(target, value);
        }

        /// <summary>Invokes a MonoBehaviour's private Awake() directly. EditMode tests never
        /// enter Play Mode and these components have no [ExecuteAlways], so Awake() never
        /// runs on its own (same reason the project's own Editor setup tools can safely call
        /// AddComponent before wiring serialized fields) — use this only when a test
        /// specifically needs Awake-initialized state (e.g. CarryableItem's cached
        /// Rigidbody).</summary>
        public static void InvokeAwake(object target) => InvokeMethod(target, "Awake");

        public static void InvokeMethod(object target, string methodName)
        {
            MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (method == null)
            {
                throw new System.MissingMethodException(target.GetType().FullName, methodName);
            }

            method.Invoke(target, null);
        }
    }
}
