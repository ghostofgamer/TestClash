using UnitsContent;
using UnityEngine;

namespace SOContent
{
    [CreateAssetMenu(menuName = "Units/Base Stats", fileName = "New Base Stats Asset")]
    public class BaseUnitStats : ScriptableObject
    {
        public UnitStats stats;
    }
}