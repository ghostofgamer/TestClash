using System;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] private Army _armyA;
    [SerializeField] private Army _armyB;

    private bool _isWork = true;

    public event Action BattleEnded;

    void Update()
    {
        if (!_isWork)
            return;

        if (_armyA.IsDefeated())
            EndBattle(_armyB);

        if (_armyB.IsDefeated())
            EndBattle(_armyA);
    }

    void EndBattle(Army winner)
    {
        _isWork = false;
        BattleEnded?.Invoke();
    }
}