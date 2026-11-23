using UnityEngine;

public class UpgradesActivationObjects : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    [SerializeField] private GameObject avaliationsObject;
    [SerializeField] private GameObject _postButton;

    private void Start()
    {
        if (GameController.Instance.UpgradeManager.AbaComentsOn && !_postButton.activeSelf)
        {
            comment.SetActive(true);
        }
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !_postButton.activeSelf)
        {
            avaliationsObject.SetActive(true);
        }

    }
    private void OnEnable()
    {
        if (GameController.Instance.UpgradeManager.AbaComentsOn && !_postButton.activeSelf)
        {
            comment.SetActive(true);
        }
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !_postButton.activeSelf)
        {
            avaliationsObject.SetActive(true);
        }
    }
    public void ActivationUpgrades()
    {
        if (GameController.Instance.UpgradeManager.AbaComentsOn && !_postButton.activeSelf)
        {
            comment.SetActive(true);
        }
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !_postButton.activeSelf)
        {
            avaliationsObject.SetActive(true);
        }
    }
}


