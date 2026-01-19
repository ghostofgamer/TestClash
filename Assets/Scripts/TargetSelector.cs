using UnitsContent;
using UnityEngine;

public static class TargetSelector
{
    public static Unit FindClosestEnemy(Unit self)
    {
        Unit closest = null;
        float minDistance = float.MaxValue;

        foreach (Unit unit in Object.FindObjectsOfType<Unit>())
        {
            if (unit == self) continue;                             
            if (unit.Team == self.Team) continue;                 
            if (!unit.gameObject.activeInHierarchy) continue;     

            float dist = Vector3.Distance(self.transform.position, unit.transform.position);

            if (dist < minDistance)
            {
                minDistance = dist;
                closest = unit;
            }
        }

        return closest;
    }
}
