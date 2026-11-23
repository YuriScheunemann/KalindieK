using UnityEngine;

public class PanelPostage : MonoBehaviour
{
    [SerializeField] private GameObject _postButton;
    [SerializeField] private UpgradesActivationObjects _upgradesActivationObjects;
    void Start()
    {
        if(!_postButton.activeSelf)
            _upgradesActivationObjects.ActivationUpgrades();
    }
}
