using UnityEngine;
using UnityEngine.U2D;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine.UI;
namespace PeopleFlow
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public bool startGame = false;
        public bool test = false;
        [ShowIf("test")] public int testLevelIndex = 1;
        #region  UI
        [Header("UI")]
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI timeText;
        public float maxTime = 60f;
        public float currentTime = 0f;
        public Image capacityBar;
        public TextMeshProUGUI capacityText;
        public Transform winPanel;
        public Transform losePanel;
        public void BackToMenu()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
        }
        public void ResetLevel()
        {
            startGame = false;
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
        public void NextLevel()
        {
            startGame = false;
            LevelData.levelIndex++;
                if (LevelData.levelIndex > LevelData.maxLevel)
                {
                    LevelData.levelIndex = 1;
                }
            UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        } 
        public void Fail(){
            startGame = false;
            losePanel.gameObject.SetActive(true);   
            losePanel.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
            DOVirtual.DelayedCall(1f, () => ResetLevel());
        }
        public void Win(){
            startGame = false;
            winPanel.gameObject.SetActive(true);
            winPanel.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
            DOVirtual.DelayedCall(1f, () => NextLevel());
        }
        public void  SetCapacityUI()
        {
            capacityBar.fillAmount = (float)currentCapacity / maxCapacity;
            capacityText.text = $"{currentCapacity}/{maxCapacity}";
        }
        #endregion
        #region Map
        [Header("Map")]
        [SerializeField] private MapController currentMap;
        public int maxCapacity = 5;
        public int currentCapacity = 0;
         public void LoadMap()
        {
            var initMap = Resources.Load<MapController>($"Maps/Map"+LevelData.levelIndex);
            currentMap = Instantiate(initMap);
            if (currentMap != null) 
            {
                maxTime = currentMap.maxTime;
                currentTime = maxTime;
                maxCapacity = currentMap.maxCapacity;
                currentMap.SetCameraSize();
                CreatePlayerPath();
            }
        }
        int numMiddlePoints = 10;
        public void CreatePlayerPath()
        {
            playerPath.Clear();
            if (currentMap == null) return;

            Spline spline = currentMap.mapDesign.spline;
            Transform splineTransform = currentMap.mapDesign.transform;
            int pointCount = spline.GetPointCount();
            if (pointCount == 0) return;

            for (int i = 0; i < pointCount; i++)
            {
                int next = (i + 1) % pointCount;
                Vector3 p0 = splineTransform.TransformPoint(spline.GetPosition(i));
                Vector3 p1 = splineTransform.TransformPoint(spline.GetPosition(i) + spline.GetRightTangent(i));
                Vector3 p3 = splineTransform.TransformPoint(spline.GetPosition(next));
                Vector3 p2 = splineTransform.TransformPoint(spline.GetPosition(next) + spline.GetLeftTangent(next));

                for (int j = 0; j <= numMiddlePoints; j++)
                {
                    float t = (float)j / (numMiddlePoints + 1);
                    Vector3 pos = CubicBezier(p0, p1, p2, p3, t);
                    playerPath.Add(new Vector2(pos.x, pos.y));
                }
            }
        }

        private Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float u = 1f - t;
            return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
        }
        #endregion
        #region GamePlay
        [Header("GamePlay")]
        public Player playerPrefab;
        public Hole holePrefab;
        public List<Vector2> playerPath = new List<Vector2>();
        public List<Hole> holes = new List<Hole>();
        #endregion
        private void Awake()
        {
            Instance = this;
        }
        private void OnDestroy()
        {
            Instance = null;
        }
        void Start()
        {
            if (test)LevelData.levelIndex = testLevelIndex;
            levelText.text = $"Level {LevelData.levelIndex}";
            LoadMap();
            StartCoroutine(StartGameCountdown());
        }
       
        IEnumerator StartGameCountdown()
        {
            yield return new WaitForSeconds(1f);
            startGame = true;
        }
        float countdown = 0.25f;
        bool delayPerClick = false;
        void Update()
        {
            if(Input.GetMouseButton(0)&& startGame)
            {
                if (!delayPerClick)
                {
                    delayPerClick = true;
                    countdown = 0.25f;
                    //check nếu click vào playerboard thì gọi PlayerInit.OnPlayerClick()
                    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
                    if (hit.collider != null && hit.collider.GetComponent<PlayerInit>() != null)
                    {
                        hit.collider.GetComponent<PlayerInit>().OnPlayerClick();
                    }
                    currentCapacity++;
                    SetCapacityUI();
                    if (currentCapacity > maxCapacity)
                    {
                        Fail();
                    }
                }
            }
            if (delayPerClick)
            {
                countdown -= Time.deltaTime;
                if (countdown <= 0)
                {
                    delayPerClick = false;
                }
            }
        }
        // Update is called once per frame
        void FixedUpdate()
        {
            if (startGame)
            {
                currentTime -= Time.deltaTime;
                timeText.text = $"Time: {currentTime:F2}s";
                if (currentTime <= 0)
                {
                    Fail();
                }
            }
        }
        void OnDrawGizmos()
        {
            if (playerPath == null) return;

            Gizmos.color = Color.red;
            for (int i = 0; i < playerPath.Count - 1; i++)
            {
                Gizmos.DrawLine(playerPath[i], playerPath[i + 1]);
                Gizmos.DrawSphere(playerPath[i], 0.05f);
            }
            // Draw the last point
            if (playerPath.Count > 0)
            {
                Gizmos.DrawSphere(playerPath[playerPath.Count - 1], 0.05f);
            }
        }
    }

}