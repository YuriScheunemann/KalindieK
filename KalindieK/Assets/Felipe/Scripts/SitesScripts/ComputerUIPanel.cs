using UnityEngine;

public class ComputerPanelUI : MonoBehaviour
{
    public ComputerPanel panelType;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
