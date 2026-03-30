using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bonbongame.Ultils
{
    public enum SortingLayer
    {
        Background,
        Default,
        MainCanvas,
        Effects,
        Guide
    }
    public class MeshRendererLayerSetting : MonoBehaviour
    {
        public MeshRenderer meshRenderer;
        public SortingLayer sortingLayer;
        public int orderInLayer = 0;
        void OnValidate()
        {
            UpdateOrderInLayer();
        }
        // Start is called before the first frame update
        void Start()
        {
            if (meshRenderer == null)
            {
                meshRenderer = GetComponent<MeshRenderer>();
            }
            UpdateOrderInLayer();
        }
        public void UpdateOrderInLayer()
        {
            if (meshRenderer != null)
            {
                meshRenderer.sortingLayerName = sortingLayer.ToString();
                meshRenderer.sortingOrder = orderInLayer;
            }
        }
        // Update is called once per frame
        void Update()
        {

        }
        void FixedUpdate()
        {
            UpdateOrderInLayer();
        }
    }
}
