using UnitsContent;
using UnityEngine;

public class BattleSetup : MonoBehaviour
{
    [SerializeField] private UnitFactory _factory;
    [SerializeField] private Army _armyA;
    [SerializeField] private Army _armyB;
    [SerializeField] private int _unitsPerArmy = 20;
    [SerializeField] private float _xPos = 8;
    [SerializeField] private float _yPos = 0.5f;
    [SerializeField] private float _factor = 1.2f;
    
    void Start()
    {
        SpawnArmy(_armyA, -_xPos, 0);
        SpawnArmy(_armyB, _xPos, 1);
    }

    void SpawnArmy(Army army, float xPos, int team)
    {
        for (int i = 0; i < _unitsPerArmy; i++)
        {
            Vector3 pos = new Vector3(xPos, _yPos, i * _factor);
            Unit unit = _factory.CreateRandomUnit(pos, team);
            unit.SetTeam(team);
            army.Units.Add(unit);
        }
    }
}