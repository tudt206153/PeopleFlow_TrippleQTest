using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Bonbongame.Ultil
{
    [System.Serializable]
    public class MonoListValue
    {
        public MonoBehaviour targetScript;
        public string methodName;
        public float delayCall = 0f;
        public bool enabled = true;

    }

}