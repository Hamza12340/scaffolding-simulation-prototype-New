using UnityEngine;
namespace ScaffoldSim.Core.Placement
{
    public class GhostPreview : MonoBehaviour
    {
        public Renderer[] renderers;
        public void SetValid(bool valid)
        {
            float a = valid ? 0.4f : 0.2f;
            foreach (var r in renderers)
            {
                if (!r || !r.sharedMaterial) continue;
                var col = r.sharedMaterial.color; col.a = a;
                r.sharedMaterial.color = col;
            }
        }
    }
}