using UnityEngine;
using ScaffoldSim.Core.Elements;
namespace ScaffoldSim.Core.Data
{
    [CreateAssetMenu(menuName = "Scaffolding/Catalog")]
    public class ScaffoldCatalog : ScriptableObject
    {
        public GameObject polePrefab;
        public GameObject platformPrefab;
        public GameObject connectorPrefab;
        public GameObject GetPrefab(ElementType t) => t switch
        {
            ElementType.Pole => polePrefab,
            ElementType.Platform => platformPrefab,
            ElementType.Connector => connectorPrefab,
            _ => null
        };
    }
}