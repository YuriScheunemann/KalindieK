using TMPro;
using UnityEngine;

public class UpgradesActivationObjects : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    [SerializeField] private GameObject avaliationsObject;   
    private void OnEnable()
    {
        if (GameController.Instance.UpgradeManager.AbaComentsOn)
        {
            comment.SetActive(true);
        }
        if (GameController.Instance.UpgradeManager.AvaliationsOn)
        {
            avaliationsObject.SetActive(true);
        }
    }
}


