using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
namespace ScaffoldSim.Core.Grid
{
    public class GridManager : MonoBehaviour
    {
        public GridSettings settings;
        public Vector3 Snap(Vector3 worldPos)
        {
            float s = settings.cellSize;
            return new Vector3(
            Mathf.Round(worldPos.x / s) * s,
            Mathf.Round(worldPos.y / s) * s,
            Mathf.Round(worldPos.z / s) * s
            );
        }
        public Vector3Int WorldToCell(Vector3 worldPos)
        {
            float s = settings.cellSize;
            return new Vector3Int(
            Mathf.RoundToInt(worldPos.x / s),
            Mathf.RoundToInt(worldPos.y / s),
            Mathf.RoundToInt(worldPos.z / s)
            );
        }
        public Vector3 CellToWorld(Vector3Int cell)
        {
            return new Vector3(cell.x, cell.y, cell.z) * settings.cellSize;
        }
    }
}
