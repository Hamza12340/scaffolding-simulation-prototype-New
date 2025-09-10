using UnityEngine;
namespace ScaffoldSim.Camera
{
    public class OrbitCamera : MonoBehaviour
    {
        public Transform target; // assign an empty at scene center
        public float distance = 15f;
        public float zoomSpeed = 5f;
        public float orbitSpeed = 180f;
        public float panSpeed = 10f;
        float yaw, pitch = 30f;
        void LateUpdate()
        {
            if (!target) return;
            // zoom
            distance = Mathf.Clamp(distance - Input.mouseScrollDelta.y *
            zoomSpeed, 5f, 100f);
            // orbit (MMB)
            if (Input.GetMouseButton(2))
            {
                yaw += Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
                pitch -= Input.GetAxis("Mouse Y") * orbitSpeed * Time.deltaTime;
                pitch = Mathf.Clamp(pitch, 5f, 85f);
            }
            // pan (Shift + RMB)
            if (Input.GetKey(KeyCode.LeftShift) && Input.GetMouseButton(1))
            {
                var right = transform.right;
                var up = transform.up;
                var delta = (-right * Input.GetAxis("Mouse X") - up *
                Input.GetAxis("Mouse Y")) * panSpeed * Time.deltaTime;
                target.position += delta;
            }
            
        var rot = Quaternion.Euler(pitch, yaw, 0);
            transform.position = target.position - rot * Vector3.forward *
            distance;
            transform.rotation = rot;
        }
    }
}