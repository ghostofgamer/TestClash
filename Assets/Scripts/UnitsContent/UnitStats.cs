using UnityEngine;

namespace UnitsContent
{
    [System.Serializable]
    public class UnitStats
    {
        public float HP;
        public float ATK;
        public float Speed;
        public float AttackSpeed;
        
        [HideInInspector] public float BaseATK;
        [HideInInspector] public float BaseSpeed;

        public void Add(UnitStats other)
        {
            HP += other.HP;
            ATK += other.ATK;
            Speed += other.Speed;
            AttackSpeed += other.AttackSpeed;
        }

        public void InitBaseValues()
        {
            BaseATK = ATK;
            BaseSpeed = Speed;
        }
    }
}