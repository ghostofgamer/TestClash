using System.Collections.Generic;
using SOContent;
using UnitsContent;
using UnityEngine;

public class UnitFactory : MonoBehaviour
{
    [SerializeField] private Unit _unitPrefab;
    [SerializeField] private BaseUnitStats _baseStats;
    [SerializeField] private List<ColorModifier> _colors;
    [SerializeField] private List<ShapeModifier> _shapes;
    [SerializeField] private List<SizeModifier> _sizes;

    public Unit CreateRandomUnit(Vector3 position, int team)
    {
        GameObject unitGO = Instantiate(_unitPrefab.gameObject, position, Quaternion.identity);
        Unit unit = unitGO.GetComponent<Unit>();
        ApplyRandomModifiers(unit);
        return unit;
    }

    public void RandomizeUnit(Unit unit)
    {
        if (unit == null)
            return;

        ApplyRandomModifiers(unit);
    }

    private void ApplyRandomModifiers(Unit unit)
    {
        var color = _colors[Random.Range(0, _colors.Count)];
        var shape = _shapes[Random.Range(0, _shapes.Count)];
        var size = _sizes[Random.Range(0, _sizes.Count)];
        UnitStats statsInstance = new UnitStats();
        statsInstance.Add(_baseStats.stats);
        statsInstance.Add(color.Modifier);
        statsInstance.Add(shape.Modifier);
        statsInstance.Add(size.Modifier);
        statsInstance.InitBaseValues();
        unit.InitStats(statsInstance);
        unit.UnitInitializer.SetShapePrefab(shape.Prefab);
        unit.UnitInitializer.SetMaterial(color.Material);
    }
}