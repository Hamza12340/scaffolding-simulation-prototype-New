using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace ScaffoldSim.Core.Grid
{
    [CreateAssetMenu(menuName = "Scaffolding/Grid Settings")]
    public class GridSettings : ScriptableObject
    {
        [Min(0.01f)] public float cellSize = 1f;
        public LayerMask groundMask;
    }
}