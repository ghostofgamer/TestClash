using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UnitMorale : MonoBehaviour
{
    [HideInInspector] public float Morale;

    [FormerlySerializedAs("moraleIndicator")] [Header("UI")] [SerializeField]
    private Image _moraleIndicator;

    public void UpdateVisual()
    {
        if (_moraleIndicator != null)
            _moraleIndicator.color = Color.Lerp(Color.red, Color.green, Morale);
    }
}