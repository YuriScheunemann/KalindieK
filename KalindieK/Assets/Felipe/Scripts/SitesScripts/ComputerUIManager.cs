using UnityEngine;
using System.Collections.Generic;

public class ComputerUIManager : MonoBehaviour
{
    public List<ComputerPanelUI> panels;
    public List<ComputerButton> buttons;


    private Dictionary<ComputerPanel, ComputerPanelUI> panelDict;
    private Stack<ComputerPanel> history = new Stack<ComputerPanel>();

    private ComputerPanel currentPanel;

    void Awake()
    {
        panelDict = new Dictionary<ComputerPanel, ComputerPanelUI>();

        foreach (var panel in panels)
        {
            panelDict.Add(panel.panelType, panel);
            panel.Hide();
        }
    }

    void Start()
    {
        OpenPanel(ComputerPanel.Desktop);
    }

   public void OpenPanel(ComputerPanel panel)
{
    if (panel != currentPanel)
    {
        history.Push(currentPanel);
    }

    foreach (var p in panelDict.Values)
    {
        p.Hide();
    }

    var selectedPanel = panelDict[panel];

    selectedPanel.Show();

    // 🔥 ISSO RESOLVE TUDO
    selectedPanel.transform.SetAsLastSibling();

    currentPanel = panel;
}

    public void GoBack()
    {
        if (history.Count == 0)
            return;

        ComputerPanel previous = history.Pop();

        foreach (var p in panelDict.Values)
        {
            p.Hide();
        }

        panelDict[previous].Show();

        currentPanel = previous;
    }
    public void OpenDesktop()
{
    OpenPanel(ComputerPanel.Desktop);
}

}
