using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.U2D;

namespace PeopleFlow
{
    public class MapController : MonoBehaviour
    {
        public float maxTime = 60f;
        public float maxCameraSize = 6f;
        public SpriteShapeController mapDesign;
        public int maxCapacity = 5;
        
        // Start is called before the first frame update
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        public void SetCameraSize()
        {
            Camera.main.orthographicSize = Mathf.Clamp(maxCameraSize, 1f, maxCameraSize);
        }
    }

}