using System.Collections.Generic;
using UnityEngine;
using ScaffoldSim.Core.Elements;
namespace ScaffoldSim.Core.Physics
{
    public class SpatialIndex
    {
 
private readonly Dictionary<Vector3Int, ScaffoldElement> _cells = new();
        public bool TryGet(Vector3Int cell, out ScaffoldElement e) =>
        _cells.TryGetValue(cell, out e);
        public bool IsOccupied(Vector3Int cell) => _cells.ContainsKey(cell);
        public void Insert(Vector3Int cell, ScaffoldElement e) => _cells[cell]
        = e;
        public void Remove(Vector3Int cell)
        {
            _cells.Remove(cell);
        }
        public IEnumerable<KeyValuePair<Vector3Int, ScaffoldElement>> All() =>
        _cells;
    }
}