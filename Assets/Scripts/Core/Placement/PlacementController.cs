using UnityEngine;
using ScaffoldSim.Core.Grid;
using ScaffoldSim.Core.Elements;
using ScaffoldSim.Core.Data;
using ScaffoldSim.Core.Physics;
using System.Collections;
using ScaffoldSim.Core.Physics;

namespace ScaffoldSim.Core.Placement
{
    public class PlacementController : MonoBehaviour
    {
        public GridManager grid;
        public ScaffoldCatalog catalog;
        public StabilitySystem stability;
        public LayerMask placementMask; // ground + elements
        public KeyCode rotateKey = KeyCode.R;
        public KeyCode deleteMouse = KeyCode.Mouse1;
        ElementType _currentType = ElementType.Pole;
        GameObject _ghostInstance;
        GhostPreview _ghost;
        Quaternion _currentRot = Quaternion.identity;
        CommandHistory _history = new();
        void Start()
        {
            SpawnGhost();
        }
        void Update()
        {
            HandleHotkeys();
            UpdateGhost();
            if (Input.GetMouseButtonDown(0)) TryPlace();
            if (Input.GetMouseButtonDown(1)) TryDelete();
            if (Input.GetKeyDown(KeyCode.Z)) _history.Undo();
            if (Input.GetKeyDown(KeyCode.Y)) _history.Redo();
        }
        void HandleHotkeys()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1)) SetType(ElementType.Pole);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SetType(ElementType.Platform);
            if (Input.GetKeyDown(KeyCode.Alpha3))
                SetType(ElementType.Connector);
            if (Input.GetKeyDown(rotateKey)) _currentRot *= Quaternion.Euler(0,
            90, 0);
        }
        void SetType(ElementType t)
        {
            if (_currentType == t) return;
            _currentType = t;
            DestroyGhost();
             
        SpawnGhost();
        }
        void SpawnGhost()
        {
            var prefab = catalog.GetPrefab(_currentType);
            _ghostInstance = Instantiate(prefab);
            foreach (var rb in
            _ghostInstance.GetComponentsInChildren<Rigidbody>()) rb.isKinematic = true;
            _ghost = _ghostInstance.AddComponent<GhostPreview>();
            _ghost.renderers =
            _ghostInstance.GetComponentsInChildren<Renderer>();
        }
        void DestroyGhost()
        {
            if (_ghostInstance) Destroy(_ghostInstance);
            _ghostInstance = null; _ghost = null;
        }
        bool RaycastMouse(out RaycastHit hit)
        {
            Ray r = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);
            return UnityEngine.Physics.Raycast(r, out hit, 1000f, placementMask,
            QueryTriggerInteraction.Ignore);
        }
        void UpdateGhost()
        {
            if (!_ghostInstance) return;
            if (!RaycastMouse(out var hit)) return;
            var snapped = grid.Snap(hit.point);
            _ghostInstance.transform.SetPositionAndRotation(snapped,
            _currentRot);
            var cell = grid.WorldToCell(snapped);
            bool valid = !stability.index.IsOccupied(cell);
            _ghost.SetValid(valid);
        }
        void TryPlace()
        {
            if (!_ghostInstance) return;
            if (!RaycastMouse(out var hit)) return;
            var snapped = grid.Snap(hit.point);
            var cell = grid.WorldToCell(snapped);
            if (stability.index.IsOccupied(cell)) return;
            
        var prefab = catalog.GetPrefab(_currentType);
            var go = Instantiate(prefab, snapped, _currentRot);
            var e = go.GetComponent<ScaffoldElement>();
            e.OnPlaced(cell, _currentRot);
            _history.Execute(new PlaceCommand(e, stability));
        }
        void TryDelete()
        {
            if (!RaycastMouse(out var hit)) return;
            var e = hit.collider.GetComponentInParent<ScaffoldElement>();
            if (!e) return;
            _history.Execute(new DeleteCommand(e, stability));
        }
        class PlaceCommand : CommandHistory.ICommand
        {
            readonly ScaffoldElement e; readonly StabilitySystem s;
            public PlaceCommand(ScaffoldElement e, StabilitySystem s)
            {
                this.e = e; this.s = s;
            }
            public void Do() { s.Register(e); }
            public void Undo()
            {
                s.Unregister(e); if (e)
                    GameObject.Destroy(e.gameObject);
            }
        }
        class DeleteCommand : CommandHistory.ICommand
        {
            readonly ScaffoldElement e; readonly StabilitySystem s; Vector3
            pos; Quaternion rot; Vector3Int cell; ElementType t; GameObject prefab;
            public DeleteCommand(ScaffoldElement e, StabilitySystem s)
            {
                this.e = e; this.s = s; pos = e.transform.position;
                rot = e.transform.rotation; cell = e.cell; t = e.elementType;
                prefab =
                s.GetComponentInParent<ScaffoldSim.Core.Data.ScaffoldCatalog>().GetPrefab(t);
            }
            public void Do()
            {
                s.Unregister(e); if (e)
                    GameObject.Destroy(e.gameObject);
            }
            public void Undo()
            {
                var go = GameObject.Instantiate(prefab, pos, rot);
                var ne = go.GetComponent<ScaffoldElement>(); ne.OnPlaced(cell, rot);
                s.Register(ne);
            }
        }
    }
}