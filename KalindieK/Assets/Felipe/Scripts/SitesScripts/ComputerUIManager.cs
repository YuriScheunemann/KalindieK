using UnityEngine;
using System.Collections.Generic;

public class ComputerUIManager : MonoBehaviour
{
  /*  public List<ComputerPanelUI> panels;
    public List<ComputerButton> buttons;

    private Dictionary<ComputerPanel, ComputerPanelUI> panelDict;
    private Stack<ComputerPanel> history = new Stack<ComputerPanel>();

    private ComputerPanel currentPanel;

    void Awake()
    {
        panelDict = new Dictionary<ComputerPanel, ComputerPanelUI>();

        foreach (var panel in panels)
        {
              Debug.Log("Adicionando: " + panel.panelType);
            panelDict.Add(panel.panelType, panel);
            panel.Hide();
        }
    }


    public void OpenPanel(ComputerPanel panel)
    {
        var selectedPanel = panelDict[panel];

        if (history.Contains(panel))
        {
            Stack<ComputerPanel> temp = new Stack<ComputerPanel>();

            while (history.Count > 0)
            {
                var top = history.Pop();

                if (top == panel)
                    break;

                temp.Push(top);
            }

            while (temp.Count > 0)
            {
                history.Push(temp.Pop());
            }

            history.Push(panel);

            selectedPanel.transform.SetAsLastSibling();
            currentPanel = panel;
            return;
        }
        // 🔥 Abre normalmente
        selectedPanel.Show();
        selectedPanel.transform.SetAsLastSibling();

        history.Push(panel);
        currentPanel = panel;
    }

    public void GoBack()
    {
        if (history.Count == 0)
            return;

        ClosePanel(history.Peek());
    }

    public void OpenDesktop()
    {
        OpenPanel(ComputerPanel.Desktop);
    }

    public void ClosePanel(ComputerPanel panel)
    {
        if (!history.Contains(panel))
            return;

        Stack<ComputerPanel> temp = new Stack<ComputerPanel>();

        while (history.Count > 0)
        {
            var top = history.Pop();

            if (top == panel)
                break;

            temp.Push(top);
        }

        while (temp.Count > 0)
        {
            history.Push(temp.Pop());
        }

        // ❌ Esconde o painel fechado
        panelDict[panel].Hide();

        // 🔝 Define o novo painel ativo
        if (history.Count > 0)
        {
            var topPanel = history.Peek();
            panelDict[topPanel].transform.SetAsLastSibling();
            currentPanel = topPanel;
        }
        else
        {
            // 🔥 CORREÇÃO IMPORTANTE
            currentPanel = ComputerPanel.Desktop;
            panelDict[ComputerPanel.Desktop].Show();
        }
    }*/
    
}
