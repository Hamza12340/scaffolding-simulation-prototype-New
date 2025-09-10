using UnityEngine;
namespace ScaffoldSim.Core.Elements
{
    public class Socket : MonoBehaviour
    {
        public string id = "default";
 
    public ElementType accepts = ElementType.Connector; // who can connect here

        public float radius = 0.15f; // proximity for snap

        public Vector3 WorldPosition => transform.position;
    }
}