using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

namespace PeopleFlow
{
    [System.Serializable]
    public class HoleData
    {
        public PlayerColor color;
        public int count;
    }
    public class HoleInit : MonoBehaviour
    {
        [SerializeField] private float firstPostionY = 0f;
        [SerializeField] private float firstPostionX = 0f;
        [SerializeField] private float yOffset = 0.45f;
        public bool flip = false;
        [SerializeField] private HoleData[] holeDatas;
        [SerializeField] private List<Hole> holes = new List<Hole>();
        

        // Start is called before the first frame update
        void Start()
        {
            InitHole();
            holes[0].GetComponent<Collider2D>().enabled = true;
            holes[0].countText.gameObject.SetActive(true);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        public void InitHole()
        {
            for (int i = 0; i < holeDatas.Length; i++)
            {
                var hole = Instantiate(GameManager.Instance.holePrefab, transform);
                    hole.holeIndex = (int)holeDatas[i].color;
                    hole.holeInit = this;
                    hole.SetColor();
                    hole.SetCount(holeDatas[i].count);   
                    hole.transform.localPosition = new Vector3(firstPostionX+ (flip ? -i * yOffset : i * yOffset), firstPostionY , 0f);
                    holes.Add(hole);
                    GameManager.Instance.holes.Add(hole);
                if(i>1) hole.gameObject.SetActive(false);
            }
        }
        public void UpdateHole()
        {
            GameManager.Instance.holes.Remove(holes[0]);
            holes.RemoveAt(0);
            for (int i = 0; i < holes.Count; i++)
            {
                holes[i].transform.localPosition = new Vector3(firstPostionX + (flip ? -i * yOffset : i * yOffset), firstPostionY, 0f);
            }
            if (GameManager.Instance.holes.Count <= 0) 
            {
                DOVirtual.DelayedCall(1f, () => GameManager.Instance.Win());
                return;
            }
            if (holes.Count > 0)
            {
               for (int i = 0; i < holes.Count; i++)
                {
                    if (i == 0)
                    {
                        holes[i].GetComponent<Collider2D>().enabled = true;
                        holes[i].countText.gameObject.SetActive(true);
                    }
                    else if (i == 1)
                    {
                        holes[i].gameObject.SetActive(true);
                    }
                    else
                    {
                         holes[i].gameObject.SetActive(false);
                    }
                }
            }
        }
    }

}