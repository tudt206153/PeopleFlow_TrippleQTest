using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PeopleFlow
{
    [System.Serializable]
    public class PlayerData
    {
        public PlayerColor color;
        public int count;
    }
    public class PlayerInit : MonoBehaviour
    {
        [SerializeField] private float firstPostionY = 2.125f;
        [SerializeField] private float firstPostionX = -0.125f;
        [SerializeField] private float yOffset = 0.25f;
        [SerializeField] private PlayerData[] playerData;
        [SerializeField] private List<Player> players = new List<Player>();
        // Start is called before the first frame update
        void Start()
        {
            InitPlayer();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        public void OnPlayerClick()
        {
            //di chuyển player đầu tiên theo playerPath được tạo bởi CreatePlayerPath() trong GameManager
            if (players.Count > 0 && GameManager.Instance.playerPath.Count > 0)
            {
                Debug.LogError("Player clicked, moving player along path");
                players[0].StartMoving();
                players[0].GetComponent<Collider2D>().enabled = true;
                players.RemoveAt(0);
                UpdatePlayer();
            }
        }
        public void InitPlayer()
        {
            for (int i = 0; i < playerData.Length; i++)
            {
                for (int j = 0; j < playerData[i].count; j++)
                {
                    CreatePlayer(i, j);
                }   
            }
        }
        public void CreatePlayer(int colorIndex, int countIndex)
        {
            var player = Instantiate(GameManager.Instance.playerPrefab, transform);
            player.playerIndex = (int)playerData[colorIndex].color;
            player.SetColor();
            player.transform.localPosition = new Vector3(firstPostionX, firstPostionY - (colorIndex * playerData[colorIndex].count + countIndex) * yOffset, 0f);
            players.Add(player);
        }

        public void UpdatePlayer()
        {
            for (int i = 0; i < playerData.Length; i++)
            {
                for (int j = 0; j < playerData[i].count; j++)                
                {
                    int index = i * playerData[i].count + j;
                    if (index < players.Count)
                    {
                        players[index].transform.localPosition = new Vector3(firstPostionX, firstPostionY - index * yOffset, 0f);
                    }
                }
            }
        }
    }

}