using System;
using System.Collections.Generic;
using UnityEngine;
using ScaffoldSim.Core.Elements;
namespace ScaffoldSim.Core.Data
{
    [Serializable]
    public class ElementRecord
    {
        public ElementType type;
        public Vector3Int cell;
        public Vector3 rotationEuler;
    }
    [Serializable]
    public class SaveData
    {
        public List<ElementRecord> elements = new();
    }
}