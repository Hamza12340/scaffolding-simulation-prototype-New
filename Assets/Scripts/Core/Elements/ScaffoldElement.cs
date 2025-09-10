using UnityEngine;
namespace ScaffoldSim.Core.Elements
{
    [RequireComponent(typeof(Rigidbody))]
    public  class ScaffoldElement : MonoBehaviour
    {
        public ElementType elementType;
        public Socket[] sockets; // assign in prefab
        [HideInInspector] public Vector3Int cell; // snapped location
        [HideInInspector] public Quaternion gridRotation;
        Rigidbody _rb;
        public Rigidbody Body => _rb ? _rb : (_rb = GetComponent<Rigidbody>());
        public virtual void SetKinematic(bool value)
        {
            Body.isKinematic = value;
            Body.useGravity = !value;
        }
        public virtual void OnPlaced(Vector3Int cell, Quaternion rot)
        {
            this.cell = cell;
            gridRotation = rot;
            transform.position = transform.position; // already set by placement
            transform.rotation = rot;
            SetKinematic(true);
        }
        public virtual void OnUnsupported()
        {
            SetKinematic(false);
        }

public virtual void OnSupported()
        {
            SetKinematic(true);
            Body.velocity = Vector3.zero;
            Body.angularVelocity = Vector3.zero;
        }
    }
}