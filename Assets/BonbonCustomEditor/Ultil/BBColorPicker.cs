using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Bonbongame.Ultils
{
    [CreateAssetMenu(menuName = "BonBonGame/BBColorPicker")]
    [System.Serializable]
    public class BBColorPicker : ScriptableObject
    {
        public List<Color> colorList = new List<Color>();
        public List<Gradient> gradientColorList = new List<Gradient>();
        [ColorUsage(true, true)] public List<Color> hdrColorList = new List<Color>();

    }

}