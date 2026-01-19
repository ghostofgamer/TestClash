using TMPro;
using UnityEngine;

public class TeamLabel : MonoBehaviour
{
    [SerializeField] private TMP_Text _teamText;

    private void LateUpdate()
    {
        transform.LookAt(
            transform.position + Camera.main.transform.forward,
            Camera.main.transform.up
        );
    }

    public void Init(int value)
    {
        _teamText.text = value.ToString();
    }
}