using Enums;
using UnitsContent;
using UnityEngine;

namespace SOContent
{
    [CreateAssetMenu(menuName = "Unit Modifiers/Color", fileName = "New Color Modifier")]
    public class ColorModifier : ScriptableObject
    {
        [SerializeField]private UnitColor _color;
        [SerializeField]private UnitStats _modifier;
        [SerializeField]private Material _material;
        
        public UnitColor Color => _color;
        public UnitStats Modifier => _modifier;
        public Material Material => _material;
    }
}