using UnityEngine;

public class ActiveAndDesactivePanels : MonoBehaviour
{
    private Camera cam;

    bool isPanelActive = false;

    [Header("Sounds")]
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;

    private void Start()
    {
        cam = Camera.main;
        listener = cam.GetComponent<AudioSource>();
    }
    public void TogglePanel(GameObject panel)
    {
        if(isPanelActive = !isPanelActive)
        {
            listener.PlayOneShot(clickSound);
            panel.SetActive(true);           
        }       
        else
        {
            listener.PlayOneShot(clickSound);
            panel.SetActive(false);
        }  
    }
}
