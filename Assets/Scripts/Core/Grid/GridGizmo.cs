using UnityEngine;
namespace ScaffoldSim.Core.Grid
{
    [ExecuteAlways]
    public class GridGizmo : MonoBehaviour
    {
        public GridManager grid;
        public int size = 20;
        public Color color = new Color(1, 1, 1, 0.1f);
        void OnDrawGizmos()
        {
            if (!grid) return;
            Gizmos.color = color;
            float s = grid.settings.cellSize;
            int half = size / 2;
            for (int x = -half; x <= half; x++)
                for (int z = -half; z <= half; z++)
                {
                    Vector3 a = new Vector3(x, 0, z) * s;
                    Vector3 b = new Vector3(x + 1, 0, z) * s;
                    Vector3 c = new Vector3(x, 0, z + 1) * s;
                    Gizmos.DrawLine(a, b);
                    Gizmos.DrawLine(a, c);
                }
        }
    }
}