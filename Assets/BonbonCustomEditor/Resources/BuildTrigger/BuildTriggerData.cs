using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Bonbongame.EditorConfig
{
    [CreateAssetMenu(menuName = "Stickman/BonbonCustomEditor/BuildTriggerData")]
    public class BuildTriggerData : ScriptableObject
    {
        public string path = "Build/";
        public string buildName = "";
        public bool useKeystore = false;
        public string keystorePass = "";
        public string keyaliasName = "";
        public string keyaliasPass = "";
    }
}
