using UnityEditor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Bonbongame.Ultil
{
    [CustomEditor(typeof(MonoListCaller), true)]
    [CanEditMultipleObjects]
    public class MonoListCallerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            MonoListCaller monoListCaller = (MonoListCaller)target;

            // Add clickable script field
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.ObjectField("Script", MonoScript.FromMonoBehaviour(monoListCaller), typeof(MonoScript), false);
            EditorGUI.EndDisabledGroup();
            EditorGUILayout.Space();
            //add Title align center
            GUIStyle titleStyle = new GUIStyle(EditorStyles.boldLabel)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 16,
                fontStyle = FontStyle.Bold,
                // Set the color of the title
                normal = new GUIStyleState { textColor = Color.green }

            };
            EditorGUILayout.LabelField("✧✧✧ Method Caller ✧✧✧", titleStyle);
            EditorGUILayout.Space(20);
            SerializedProperty monoListTypeProperty = serializedObject.FindProperty("monoListType");
            EditorGUILayout.PropertyField(monoListTypeProperty, new GUIContent("MonoList Type"));

            if ((MonoListType)monoListTypeProperty.enumValueIndex == MonoListType.SingleValue)
            {
                SerializedProperty valuesProperty = serializedObject.FindProperty("monoListValue");
                EditorGUILayout.PropertyField(valuesProperty, true);
            }
            else if ((MonoListType)monoListTypeProperty.enumValueIndex == MonoListType.MultipleValues)
            {
                SerializedProperty valuesProperty = serializedObject.FindProperty("monoListValues");

                EditorGUILayout.PropertyField(valuesProperty, true);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }

}