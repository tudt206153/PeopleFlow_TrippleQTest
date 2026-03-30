using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;

namespace Bonbongame.Ultil
{
    public enum MonoListType
    {
        SingleValue,
        MultipleValues
    }
    public class MonoListCaller : MonoBehaviour
    {
        [HideInInspector] public MonoListType monoListType = MonoListType.SingleValue;
        [Header("MonoCaller Value")]
        [Tooltip("Use MonoListValue for single value or MonoList for multiple values")]
        [HideInInspector] public MonoListValue monoListValue;
        [Header("MonoCaller Values")]
        [Tooltip("Use MonoListValue for single value or MonoList for multiple values")]
        [HideInInspector] public MonoListValue[] monoListValues;

        public bool runAtStart = false;
        // Start is called before the first frame update
        void Start()
        {
            if (runAtStart)
            {
                if (monoListType == MonoListType.MultipleValues)
                {
                    CallMultipleMethods();
                }
                else
                {
                    CallSingleMethod();
                }
            }
        }

        public void CallSingleMethod()
        {
            if (monoListType == MonoListType.SingleValue && monoListValue != null
                && monoListValue.targetScript != null
                && monoListValue.enabled)
            {
                RunMethodByName(monoListValue.targetScript, monoListValue.methodName, monoListValue.delayCall);
            }
            else
            {
                Debug.LogError("MonoListValue is null or methodName is empty or targetScript is null or MonoListValue is disabled.");
            }
        }
        public void CallMultipleMethods()
        {
            if (monoListType == MonoListType.MultipleValues && monoListValues != null)
            {
                foreach (var item in monoListValues)
                {
                    if (item != null && item.targetScript != null && item.enabled)
                    {
                        RunMethodByName(item.targetScript, item.methodName, item.delayCall);
                    }
                }
            }
            else
            {
                Debug.LogError("MonoListValues is null or MonoListType is not set to MultipleValues.");
            }
        }
        public void CallMethodbyIndex(int Index)
        {
            if (monoListType == MonoListType.MultipleValues && monoListValues != null
                && Index >= 0 && Index < monoListValues.Length)
            {
                var item = monoListValues[Index];
                if (item != null && item.targetScript != null && item.enabled)
                {
                    RunMethodByName(item.targetScript, item.methodName, item.delayCall);
                }
            }
            else
            {
                Debug.LogError("MonoListValues is null or MonoListType is not set to MultipleValues or Index is out of range.");
            }
        }
        /// <summary>
        /// Runs a method by name from a specific target script
        /// </summary>
        /// <param name="targetScript">The MonoBehaviour script containing the method</param>
        /// <param name="methodName">The name of the method to invoke</param>
        /// <param name="delayCall">The delay before calling the method</param>
        public void RunMethodByName(MonoBehaviour targetScript, string methodName, float delayCall)
        {
            if (targetScript == null)
            {
                Debug.LogError("Target script is null!");
                return;
            }

            if (string.IsNullOrEmpty(methodName))
            {
                Debug.LogError("Method name is null or empty!");
                return;
            }

            // Get the type of the target script
            System.Type scriptType = targetScript.GetType();

            // Get the method info
            MethodInfo method = scriptType.GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            DOVirtual.DelayedCall(delayCall, () =>
            {
                if (method != null)
                {
                    try
                    {
                        // Invoke the method
                        method.Invoke(targetScript, null);
                        Debug.Log($"Successfully invoked method '{methodName}' on script '{scriptType.Name}'");
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Error invoking method '{methodName}' on script '{scriptType.Name}': {e.Message}");
                    }
                }
                else
                {
                    Debug.LogError($"Method '{methodName}' not found on script '{scriptType.Name}'");
                }
            });
        }
    }

}