using System.Collections.Generic;
using UnityEngine;
using ScaffoldSim.Core.Grid;
using ScaffoldSim.Core.Elements;
namespace ScaffoldSim.Core.Physics
{
    public class StabilitySystem : MonoBehaviour
    {
        public GridManager grid;
        public SpatialIndex index = new();
        readonly HashSet<ScaffoldElement> _supported = new();
        public void Register(ScaffoldElement e)
        {
            index.Insert(e.cell, e);
            Recompute();
        }
        public void Unregister(ScaffoldElement e)
        {
            index.Remove(e.cell);
            Recompute();
        }
 
// Core idea: an element is supported if (a) it touches ground at its 
//cell.y == 0, OR(b) it has any socket overlapping(within radius) another
//supported element's socket.
public void Recompute()
        {
            _supported.Clear();
            // Seed with ground‑touching
            Queue<ScaffoldElement> q = new();
            foreach (var kv in index.All())
            {
                var e = kv.Value;
                if (e.cell.y <= 0)
                {
                    _supported.Add(e);
                    q.Enqueue(e);
                }
            }
            // BFS over socket adjacency
            while (q.Count > 0)
            {
                var cur = q.Dequeue();
                foreach (var kv in index.All())
                {
                    var other = kv.Value;
                    if (_supported.Contains(other)) continue;
                    if (AreConnected(cur, other))
                    {
                        _supported.Add(other);
                        q.Enqueue(other);
                    }
                }
            }
            // Apply states
            foreach (var kv in index.All())
            {
                var e = kv.Value;
                if (_supported.Contains(e)) e.OnSupported();
                else
                    e.OnUnsupported();
            }
        }
        bool AreConnected(ScaffoldElement a, ScaffoldElement b)
        {
            if (a == b || a.sockets == null || b.sockets == null) return false;
           
        for (int i = 0; i < a.sockets.Length; i++)
                for (int j = 0; j < b.sockets.Length; j++)
                {
                    var sa = a.sockets[i];
                    var sb = b.sockets[j];
                    // simple: sockets within sum radii count as a connection
                    float dist = Vector3.Distance(sa.WorldPosition,
                    sb.WorldPosition);
                    if (dist <= (sa.radius + sb.radius))
                    {
                        // optional: type compatibility check
                        if (sa.accepts == b.elementType || sb.accepts ==
                        a.elementType)
                            return true;
                    }
                }
            return false;
        }
    }
}