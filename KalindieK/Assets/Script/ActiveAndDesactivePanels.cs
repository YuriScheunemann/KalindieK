using UnityEngine;

public class ActiveAndDesactivePanels : MonoBehaviour
{
    bool isPanelActive = false;   
    public void TogglePanel(GameObject panel)
    {
        if(isPanelActive = !isPanelActive)
        {
          
            panel.SetActive(true);           
        }       
        else
        {
            panel.SetActive(false);
        }  
    }
}
