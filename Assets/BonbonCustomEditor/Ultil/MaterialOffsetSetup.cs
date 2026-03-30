using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Bonbongame.Ultils
{

    public class MaterialOffsetSetup : MonoBehaviour
    {
        [SerializeField] private Material material;
        public bool moveX = true;
        public bool moveY = true;
        [SerializeField] private float speedX = 0.01f;
        [SerializeField] private float speedY = 0.01f;
        // Start is called before the first frame update
        void Start()
        {
            if (material == null)
            {
                material = GetComponent<Renderer>().material;
            }
        }
        public void MoveOffset(float x, float y)
        {
            if (moveX)
            {
                material.mainTextureOffset = new Vector2(material.mainTextureOffset.x - x, material.mainTextureOffset.y);
            }
            if (moveY)
            {
                material.mainTextureOffset = new Vector2(material.mainTextureOffset.x, material.mainTextureOffset.y - y);
            }
        }
        // Update is called once per frame
        void Update()
        {
            MoveOffset(speedX * Time.deltaTime, speedY * Time.deltaTime);
        }
    }
}