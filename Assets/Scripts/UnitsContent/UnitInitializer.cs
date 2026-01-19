using UnityEngine;

namespace UnitsContent
{
    public class UnitInitializer : MonoBehaviour
    {
        [SerializeField] private GameObject _currentMesh;
        
        public void SetShapePrefab(GameObject prefabMesh)
        {
            if (_currentMesh != null)
                Destroy(_currentMesh);

            _currentMesh = Instantiate(prefabMesh, transform);
            _currentMesh.transform.localPosition = Vector3.zero;
            _currentMesh.transform.localRotation = Quaternion.identity;
        }
        
        public void SetMaterial(Material material)
        {
            if (_currentMesh != null)
            {
                var renderer = _currentMesh.GetComponent<Renderer>();

                if (renderer != null)
                    renderer.material = material;
            }
        }
    }
}