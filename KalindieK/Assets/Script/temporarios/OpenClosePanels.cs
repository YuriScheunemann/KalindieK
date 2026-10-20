using UnityEngine;

public class OpenOpenClosePanels : MonoBehaviour
{
    [SerializeField] private GameObject Openpanel;
    [SerializeField] private GameObject closePanel;
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
    [Header("ViewSystem")]    
    [SerializeField] private bool viewSystemActive = false;
    public void BtnPressedOpen()
    {
        listener.PlayOneShot(clickSound);
        Openpanel.SetActive(true);
        if (viewSystemActive)
        {
            ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
            UpgradeManager upgradeManager = GameController.Instance.GetComponent<UpgradeManager>();
            LikeAndDislike likeAndDislikeSystem = GameController.Instance.GetComponent<LikeAndDislike>();
            if (upgradeManager.AvaliationsOn == true)
                StartCoroutine(likeAndDislikeSystem.avaliationValuesAtualization());
            StartCoroutine(viewsSystem.activeViews());
            viewSystemActive = false;
        }           
    }

    public void BtnPressedClose() 
    {
        listener.PlayOneShot(clickSound);
        closePanel.SetActive(false);    
    }
}
