using UnityEngine;

public class OpenOpenClosePanels : MonoBehaviour
{
    public GameObject Openpanel;
    public GameObject closePanel;
    
    public void BtnPressedOpen()
    {
        Openpanel.SetActive(true);
    }

    public void BtnPressedClose() 
    {
        closePanel.SetActive(false);    
    }
}
