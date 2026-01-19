using System.Collections.Generic;
using UnitsContent;
using UnityEngine;

public class Army : MonoBehaviour
{
    [SerializeField] private UnitFactory _unitFactory;
    [SerializeField] private float minMultiplier = 0.5f;
    [SerializeField] private float maxMultiplier = 1.2f;

    private List<Unit> _units = new List<Unit>();
    
    public List<Unit> Units => _units;

    private void Update()
    {
        UpdateMorale();
    }

    public bool IsDefeated()
    {
        foreach (var u in _units)
        {
            if (u != null && u.gameObject.activeInHierarchy && u.IsAlive())
                return false;
        }

        return true;
    }

    public void EnableCombat()
    {
        foreach (var unit in _units)
            unit.EnableCombat();
    }

    private int CountAliveUnits()
    {
        int count = 0;

        foreach (Unit u in _units)
        {
            if (u != null && u.IsAlive())
                count++;
        }

        return count;
    }

    private void UpdateMorale()
    {
        int aliveAllies = CountAliveUnits();
        int totalAllies = _units.Count;
        float morale = totalAllies > 0 ? Mathf.Clamp01((float)aliveAllies / totalAllies) : 0f;

        foreach (Unit unit in _units)
        {
            if (unit == null) continue;
            unit.ApplyMorale(morale, minMultiplier, maxMultiplier);
        }
    }

    public void RandomizeArmy()
    {
        foreach (var unit in _units)
            _unitFactory.RandomizeUnit(unit);
    }
}