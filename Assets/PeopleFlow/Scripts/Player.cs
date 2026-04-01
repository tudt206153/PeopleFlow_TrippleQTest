using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

namespace PeopleFlow
{
    public class Player : MonoBehaviour
    {
        public int playerIndex;
        public ColorData colorData;
        public Transform[] childrens;
        public bool isMoving = false;
        public float moveSpeed = 3f;

        private List<Vector2> path;
        private int currentPathIndex = 0;
        private float segmentProgress = 0f;

        // Start is called before the first frame update
        void Start()
        {
        
        }

        public void StartMoving()
        {
            path = GameManager.Instance.playerPath;
            currentPathIndex = 0;
            segmentProgress = 0f;
            isMoving = true;
            transform.position = path[0];
        }

        // Update is called once per frame
        void Update()
        {
            if(!GameManager.Instance.startGame) return;
            if (isMoving && path != null && path.Count > 1)
            {
                int nextIndex = (currentPathIndex + 1) % path.Count;
                Vector2 current = path[currentPathIndex];
                Vector2 next = path[nextIndex];
                float segmentLength = Vector2.Distance(current, next);

                if (segmentLength > 0.001f)
                {
                    segmentProgress += (moveSpeed * Time.deltaTime) / segmentLength;
                }
                else
                {
                    segmentProgress = 1f;
                }

                if (segmentProgress >= 1f)
                {
                    segmentProgress = 0f;
                    currentPathIndex = nextIndex;
                }

                nextIndex = (currentPathIndex + 1) % path.Count;
                current = path[currentPathIndex];
                next = path[nextIndex];

                Vector2 pos = Vector2.Lerp(current, next, segmentProgress);
                transform.position = pos;

                // Rotate player to face movement direction
                Vector2 dir = (next - current).normalized;
                if (dir.sqrMagnitude > 0.001f)
                {
                    float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
                }
            }
        }
        public void SetColor()
        {
            foreach (var child in childrens)
            {
                var spriteRenderer = child.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = colorData.colors[playerIndex];
                }
            }
        }
        public void TriggerAnimation(Transform holeTransform)
        {
            GetComponent<Collider2D>().enabled = false;
            for(int i = 0; i < childrens.Length; i++)
            {
                childrens[i].DOJump(holeTransform.position, 1, 1, 0.5f).SetEase(Ease.Linear).SetDelay(0.025f * i).OnComplete(() => Destroy(gameObject));
                childrens[i].DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).SetDelay(0.025f * i   );
            }
            isMoving = false;
            Destroy(gameObject,2 );
        }
    }

}