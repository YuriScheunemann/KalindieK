using UnityEngine;

public class ComputerButton : MonoBehaviour
{
    public ComputerUIManager manager;
    public ComputerPanel panel;

    public void Open()
    {
        manager.OpenPanel(panel);
    }
}
