using UnityEngine;
 
namespace ScaffoldSim.Core.Elements
{
    public class ConnectorElement : ScaffoldElement
    {
        private void Reset()
        {
            elementType = ElementType.Connector;
        }
    }
}