using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bonbongame.Ultils
{
    public enum GizmosType
    {
        None,
        Circle,
        Rectangle,
        Polygon
    }
    public class GizmosDrawing : MonoBehaviour
    {
        public GizmosType gizmosType = GizmosType.None;

        public Color gizmosColor = Color.red;

        [Header("Circle Gizmos")]
        public float circleRadius = 1f;
        public Vector2 circleOffset = new Vector2(0, 0);
        public bool useCircleCollider = false;
        public CircleCollider2D circleCollider2D;

        [Header("Rectangle Gizmos")]
        public Vector2 boxSize = new Vector2(1, 1);
        public Vector2 boxOffset = new Vector2(0, 0);
        public bool useBoxCollider = false;
        public BoxCollider2D boxCollider2D;

        [Header("Polygon Gizmos")]

        public bool usePolygonCollider = false;
        public PolygonCollider2D polygonCollider2D;

        void OnValidate()
        {
            if (useCircleCollider && circleCollider2D == null)
            {
                circleCollider2D = GetComponent<CircleCollider2D>();
            }
            if (useBoxCollider && boxCollider2D == null)
            {
                boxCollider2D = GetComponent<BoxCollider2D>();
            }
            if (polygonCollider2D == null)
            {
                polygonCollider2D = GetComponent<PolygonCollider2D>();
            }
        }
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
        void OnDrawGizmos()
        {
            Gizmos.color = gizmosColor;
            switch (gizmosType)
            {
                case GizmosType.Circle:
                    DrawCircleGizmos();
                    break;
                case GizmosType.Rectangle:
                    DrawBoxGizmos();
                    break;
                case GizmosType.Polygon:
                    DrawPolygonGizmos();
                    break;
                default:
                    break;
            }
        }

        public void DrawCircleGizmos()
        {
            if (circleCollider2D != null && useCircleCollider)
            {
                circleRadius = circleCollider2D.radius * circleCollider2D.transform.localScale.x;
                circleOffset = circleCollider2D.offset * circleCollider2D.transform.localScale.x;
            }
            Gizmos.DrawWireSphere(transform.position + (Vector3)circleOffset, circleRadius);
        }
        public void DrawBoxGizmos()
        {
            if (boxCollider2D != null && useBoxCollider)
            {
                boxSize = boxCollider2D.size * boxCollider2D.transform.localScale.x;
                boxOffset = boxCollider2D.offset * boxCollider2D.transform.localScale.x;
            }
            Gizmos.DrawWireCube(transform.position + (Vector3)boxOffset, boxSize);
        }
        public void DrawPolygonGizmos()
        {
            if (polygonCollider2D != null && usePolygonCollider)
            {
                Gizmos.color = Color.red;
                for (int i = 0; i < polygonCollider2D.points.Length; i++)
                {
                    Vector3 pointA = polygonCollider2D.transform.TransformPoint(polygonCollider2D.points[i]);
                    Vector3 pointB = polygonCollider2D.transform.TransformPoint(polygonCollider2D.points[(i + 1) % polygonCollider2D.points.Length]);
                    Gizmos.DrawLine(pointA, pointB);
                }
            }
        }
    }
}

