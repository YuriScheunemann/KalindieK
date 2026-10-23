using UnityEngine;

public class OpenOpenClosePanels : MonoBehaviour
{
    [SerializeField] private GameObject Openpanel;
    [SerializeField] private GameObject closePanel;
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
   
    public void BtnPressedOpen()
    {
        listener.PlayOneShot(clickSound);
        Openpanel.SetActive(true);       
    }

    public void BtnPressedClose() 
    {
        listener.PlayOneShot(clickSound);
        closePanel.SetActive(false);    
    }
}
