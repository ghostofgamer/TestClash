using Enums;
using UnitsContent;
using UnityEngine;

namespace SOContent
{
    [CreateAssetMenu(menuName = "Unit Modifiers/Shape", fileName = "New Shape modifier")]
    public class ShapeModifier : ScriptableObject
    {
        [SerializeField]private UnitShape _shape;
        [SerializeField]private UnitStats _modifier;
        [SerializeField]private GameObject _prefab;
        
        public UnitShape Shape => _shape;
        public UnitStats Modifier => _modifier;
        public GameObject Prefab => _prefab;
    }
}