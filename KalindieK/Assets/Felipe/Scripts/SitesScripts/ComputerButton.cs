using UnityEngine;
using UnityEngine.UI;

public class ComputerButton : MonoBehaviour
{
    public ComputerUIManager manager;
    public ComputerPanel panel;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Open);
    }

    void Open()
    {
        manager.OpenPanel(panel);
    }

    public void SetActive(bool active)
    {
        button.interactable = !active;
    }
}
