using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

namespace PeopleFlow
{
    [Serializable]
    public enum PlayerColor
    {
        Red,
        Green,
        Blue,
        Pink,
        Cyan,
    }
    [Serializable]
    [CreateAssetMenu(menuName = "CustomScriptableObject/ColorData")]
    public class ColorData : ScriptableObject
    {
        public Color[] colors;
    }

}