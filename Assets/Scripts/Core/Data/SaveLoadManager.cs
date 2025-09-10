using System.Collections.Generic;
using System.IO;
using UnityEngine;
using ScaffoldSim.Core.Physics;
using ScaffoldSim.Core.Elements;
namespace ScaffoldSim.Core.Data
{
    public class SaveLoadManager : MonoBehaviour
    {
        public ScaffoldCatalog catalog;
        public ScaffoldSim.Core.Grid.GridManager grid;
        public StabilitySystem stability;
        public string filename = "scaffold.json";
        void Update()
        {
            if (Input.GetKey(KeyCode.LeftControl) &&
            Input.GetKeyDown(KeyCode.S)) Save();
            if (Input.GetKey(KeyCode.LeftControl) &&
            Input.GetKeyDown(KeyCode.L)) Load();
        }
        public void Save()
        {
            var data = new SaveData();
            foreach (var kv in stability.index.All())
            {
                var e = kv.Value;
                data.elements.Add(new ElementRecord
                {
                    type = e.elementType,
                    cell = e.cell,
                    rotationEuler = e.gridRotation.eulerAngles
                });
            }
            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(Path.Combine(Application.persistentDataPath,
            filename), json);
            Debug.Log($"Saved {data.elements.Count} elements →  { Application.persistentDataPath}/{ filename} ");
        }
        public void Load()
        {
            var path = Path.Combine(Application.persistentDataPath, filename);
            if (!File.Exists(path))
            {
                Debug.LogWarning("No save found");
                return;
            }
            // clear
            var toDelete = new List<ScaffoldElement>();
            foreach (var kv in stability.index.All()) toDelete.Add(kv.Value);
            foreach (var e in toDelete)
            {
                stability.Unregister(e);
                Destroy(e.gameObject);
            }
            var json = File.ReadAllText(path);
            var data = JsonUtility.FromJson<SaveData>(json);
            foreach (var r in data.elements)
            {
                var prefab = catalog.GetPrefab(r.type);
                var pos = grid.CellToWorld(r.cell);
                var rot = Quaternion.Euler(r.rotationEuler);
                var go = Instantiate(prefab, pos, rot);
                var e = go.GetComponent<ScaffoldElement>();
                e.OnPlaced(r.cell, rot);
                stability.Register(e);
            }
            Debug.Log($"Loaded {data.elements.Count} elements");
            
        }
    }
}