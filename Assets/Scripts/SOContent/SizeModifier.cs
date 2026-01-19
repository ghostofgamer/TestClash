using Enums;
using UnitsContent;
using UnityEngine;

namespace SOContent
{
    [CreateAssetMenu(menuName = "Unit Modifiers/Size", fileName = "SizeModifier")]
    public class SizeModifier : ScriptableObject
    {
        [SerializeField]private UnitSize _size;
        [SerializeField]private UnitStats _modifier;
        [SerializeField]private Vector3 _scale;
        
        public UnitSize Size => _size;
        public UnitStats Modifier => _modifier;
        public Vector3 Scale => _scale;
    }
}