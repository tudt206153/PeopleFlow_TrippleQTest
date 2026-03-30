using UnityEngine;
using UnityEditor;
using System.Reflection;
using System.Linq;

namespace Bonbongame.Ultil
{
    [CustomPropertyDrawer(typeof(MonoListValue))]
    public class MonoListPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // Calculate rects
            var indent = EditorGUI.indentLevel;
            EditorGUI.indentLevel = 0;

            var targetScriptRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
            var methodNameRect = new Rect(position.x, position.y + EditorGUIUtility.singleLineHeight + 2, position.width, EditorGUIUtility.singleLineHeight);
            var delayCallRect = new Rect(position.x, position.y + (EditorGUIUtility.singleLineHeight + 2) * 2, position.width, EditorGUIUtility.singleLineHeight);
            var enabledRect = new Rect(position.x, position.y + (EditorGUIUtility.singleLineHeight + 2) * 3, position.width, EditorGUIUtility.singleLineHeight);

            // Get properties
            var targetScriptProp = property.FindPropertyRelative("targetScript");
            var methodNameProp = property.FindPropertyRelative("methodName");
            var delayCallProp = property.FindPropertyRelative("delayCall");
            var enabledProp = property.FindPropertyRelative("enabled");

            // Draw target script field
            EditorGUI.PropertyField(targetScriptRect, targetScriptProp, new GUIContent("Target Script"));

            // Draw method name dropdown
            MonoBehaviour targetScript = targetScriptProp.objectReferenceValue as MonoBehaviour;

            if (targetScript != null)
            {
                // Get all public methods from the target script
                var methods = GetPublicMethods(targetScript);
                var methodNames = new string[methods.Length + 1];
                methodNames[0] = "None";
                for (int i = 0; i < methods.Length; i++)
                {
                    methodNames[i + 1] = methods[i];
                }

                if (methodNames.Length > 0)
                {
                    // Find current selected index
                    int selectedIndex = System.Array.IndexOf(methodNames, methodNameProp.stringValue);
                    if (selectedIndex < 0) selectedIndex = 0;

                    // Create dropdown
                    EditorGUI.BeginChangeCheck();
                    selectedIndex = EditorGUI.Popup(methodNameRect, "Method Name", selectedIndex, methodNames);

                    if (EditorGUI.EndChangeCheck())
                    {
                        methodNameProp.stringValue = selectedIndex == 0 ? "" : methodNames[selectedIndex];
                        property.serializedObject.ApplyModifiedProperties();
                    }
                }
                else
                {
                    EditorGUI.LabelField(methodNameRect, "Method Name", "No public methods found");
                    methodNameProp.stringValue = "";
                }
            }
            else
            {
                // If no target script is assigned, show regular text field
                EditorGUI.PropertyField(methodNameRect, methodNameProp, new GUIContent("Method Name"));
            }

            // Draw delay call field
            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(delayCallRect, delayCallProp, new GUIContent("Delay Call"));
            if (EditorGUI.EndChangeCheck())
            {
                property.serializedObject.ApplyModifiedProperties();
            }

            // Draw enabled field
            EditorGUI.BeginChangeCheck();
            EditorGUI.PropertyField(enabledRect, enabledProp, new GUIContent("Enabled"));
            if (EditorGUI.EndChangeCheck())
            {
                property.serializedObject.ApplyModifiedProperties();
            }

            EditorGUI.indentLevel = indent;
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            // Return height for four lines plus spacing
            return EditorGUIUtility.singleLineHeight * 4 + 8;
        }

        private string[] GetPublicMethods(MonoBehaviour script)
        {
            if (script == null) return new string[0];

            System.Type scriptType = script.GetType();
            MethodInfo[] methods = scriptType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            // Filter out Unity methods and property getters/setters
            var filteredMethods = methods.Where(m =>
                !m.Name.StartsWith("get_") &&
                !m.Name.StartsWith("set_") &&
                !IsUnityMethod(m.Name) &&
                m.GetParameters().Length == 0 && // Only parameterless methods
                m.ReturnType == typeof(void)) // Only void methods
                .Select(m => m.Name)
                .Distinct()
                .OrderBy(name => name)
                .ToArray();

            return filteredMethods;
        }

        private bool IsUnityMethod(string methodName)
        {
            // List of common Unity methods to exclude
            string[] unityMethods = {
            "Awake", "Start", "Update", "FixedUpdate", "LateUpdate",
            "OnEnable", "OnDisable", "OnDestroy", "OnApplicationFocus",
            "OnApplicationPause", "OnApplicationQuit", "OnBecameVisible",
            "OnBecameInvisible", "OnTriggerEnter", "OnTriggerStay", "OnTriggerExit",
            "OnTriggerEnter2D", "OnTriggerStay2D", "OnTriggerExit2D",
            "OnCollisionEnter", "OnCollisionStay", "OnCollisionExit",
            "OnCollisionEnter2D", "OnCollisionStay2D", "OnCollisionExit2D",
            "OnMouseDown", "OnMouseDrag", "OnMouseEnter", "OnMouseExit",
            "OnMouseOver", "OnMouseUp", "OnMouseUpAsButton", "OnDrawGizmos",
            "OnDrawGizmosSelected", "OnGUI", "OnRenderObject", "OnValidate",
            "Reset", "OnAnimatorIK", "OnAnimatorMove", "OnControllerColliderHit",
            "OnJointBreak", "OnParticleCollision", "OnWillRenderObject",
            "ToString", "Equals", "GetHashCode", "GetType", "GetComponent",
            "GetComponentInChildren", "GetComponentInParent", "GetComponents",
            "GetComponentsInChildren", "GetComponentsInParent", "CompareTag",
            "SendMessage", "SendMessageUpwards", "BroadcastMessage",
            "Invoke", "InvokeRepeating", "CancelInvoke", "IsInvoking",
            "StartCoroutine", "StopCoroutine", "StopAllCoroutines"
        };

            return unityMethods.Contains(methodName);
        }
    }

}