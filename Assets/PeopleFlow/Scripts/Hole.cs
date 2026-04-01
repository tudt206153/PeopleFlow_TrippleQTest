using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;

namespace PeopleFlow
{
    public class Hole : MonoBehaviour
    {
        public int holeIndex;
        public ColorData colorData;
        public int currentCount = 0;
        public TextMeshProUGUI countText;
        public HoleInit holeInit;
        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        public void SetColor()
        {
            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.color = colorData.colors[holeIndex];
            }
        }
        public void SetCount(int count)
        {
            currentCount += count;
            countText.text = currentCount.ToString();
            //make count text rotation always erect
            countText.transform.rotation = Quaternion.identity;
        }
        public void ReduceCount(int count)
        {
            currentCount -= count;
            countText.text = currentCount.ToString();
            if (currentCount <= 0) 
            {
                currentCount = 0; 
                holeInit.UpdateHole();
                transform.DOScale(Vector3.zero, 0.5f).OnComplete(() => Destroy(gameObject));
                GetComponent<Collider2D>().enabled = false;
            }     
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                var player = other.GetComponent<Player>();
                if (player != null && player.playerIndex == holeIndex)
                {
                    ReduceCount(4);
                    GameManager.Instance.currentCapacity--;
                    GameManager.Instance.SetCapacityUI();
                    if (GameManager.Instance.currentCapacity <= 0)
                    {
                        GameManager.Instance.currentCapacity = 0;
                    }
                    player.TriggerAnimation(transform);
                }
            }
        }
    }

}