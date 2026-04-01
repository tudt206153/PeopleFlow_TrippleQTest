using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Bonbongame.Ultils
{
    public enum GridSetupType
    {
        Null,
        This,
        Parent,
        Custom
    }
    public class BBGridControl : MonoBehaviour
    {
        public GridSetupType gridSetupType = GridSetupType.Null;
        public Grid grid;
        public bool snapX = true;
        public bool snapY = true;
        public bool isEvenX = false;
        public bool isEvenY = false;
        void OnValidate()
        {
            switch (gridSetupType)
            {
                case GridSetupType.Null:
                    grid = null;
                    break;
                case GridSetupType.Parent:
                    grid = GetComponentInParent<Grid>();
                    break;
                case GridSetupType.This:
                    grid = GetComponent<Grid>();
                    break;
                
                case GridSetupType.Custom:
                    break;
            }
            SnapToGrid();

        }
        public void SnapToGrid()
        {
            if (grid != null)
            {
                Vector3 worldPos = transform.position;
                Vector3 cellSize = grid.cellSize;

                float xPos = worldPos.x;
                float yPos = worldPos.y;

                if (snapX)
                {
                    if (isEvenX)
                    {
                        // Snap to grid lines (between cells) - find nearest grid line
                        Vector3Int cellCoords = grid.WorldToCell(worldPos);
                        Vector3 cellWorldPos = grid.CellToWorld(cellCoords);
                        Vector3 nextCellPos = grid.CellToWorld(cellCoords + Vector3Int.right);

                        // Choose the nearest grid line (cell edge)
                        float leftEdge = cellWorldPos.x;
                        float rightEdge = nextCellPos.x;

                        xPos = (Mathf.Abs(worldPos.x - leftEdge) < Mathf.Abs(worldPos.x - rightEdge)) ? leftEdge : rightEdge;
                    }
                    else
                    {
                        // Normal snapping to grid center
                        Vector3 cellCenter = grid.GetCellCenterWorld(grid.WorldToCell(worldPos));
                        xPos = cellCenter.x;
                    }
                }

                if (snapY)
                {
                    if (isEvenY)
                    {
                        // Snap to grid lines (between cells) - find nearest grid line
                        Vector3Int cellCoords = grid.WorldToCell(worldPos);
                        Vector3 cellWorldPos = grid.CellToWorld(cellCoords);
                        Vector3 nextCellPos = grid.CellToWorld(cellCoords + Vector3Int.up);

                        // Choose the nearest grid line (cell edge)
                        float bottomEdge = cellWorldPos.y;
                        float topEdge = nextCellPos.y;

                        yPos = (Mathf.Abs(worldPos.y - bottomEdge) < Mathf.Abs(worldPos.y - topEdge)) ? bottomEdge : topEdge;
                    }
                    else
                    {
                        // Normal snapping to grid center
                        Vector3 cellCenter = grid.GetCellCenterWorld(grid.WorldToCell(worldPos));
                        yPos = cellCenter.y;
                    }
                }

                transform.position = new Vector3(xPos, yPos, worldPos.z);
            }
        }
        // Start is called before the first frame update
        void Start()
        {
            switch (gridSetupType)
            {
                case GridSetupType.Null:
                    grid = null;
                    break;
                case GridSetupType.This:
                    grid = GetComponent<Grid>();
                    break;
                case GridSetupType.Parent:
                    grid = GetComponentInParent<Grid>();
                    break;
                case GridSetupType.Custom:
                    break;
            }
        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
