using UnityEngine;
using UnityEngine.UI;

public class PostButton : MonoBehaviour
{
    [Header("ScriptableObjects")]
    [SerializeField] private PostsMoneyScriptableObjects Configuration;

    [Header("OtherCodes")]    
    private UpgradeManager upgradeManager;
    private ViewsSystem viewsSystem;
    private LikeAndDislike likeAndDislike;

    [Header("Booleans")]
    public bool viewsPerButton = false;   

    [Header("Values")]
    [SerializeField] private float moneyWinPerButton;
    [SerializeField] private float viewsCap = 50f;
    [SerializeField] private float avaliationLikeCap = 5.5f;
    [SerializeField] private float avaliationDislikeCap = 1.5f;

    [Header("Sounds")]
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
    private Camera cam;
    private void Start()
    {
        cam = Camera.main;
        listener = cam.GetComponent<AudioSource>();
        viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        if (viewsSystem == null)
             return;
        
        likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
        if (likeAndDislike == null)
             return;

        upgradeManager = GameController.Instance.GetComponent<UpgradeManager>();
        if (upgradeManager == null)
            return;
    }

    public void OnButtonDown()
    {
        listener.PlayOneShot(clickSound);
        moneyWinPerButton = 12.5f;
       
        GameController.Instance.StartUpdating(Configuration, moneyWinPerButton);       

        if (viewsSystem != null)
            viewsSystem.ResetAndStartViews(viewsCap);
       
        if (likeAndDislike != null)
            likeAndDislike.ResetAndStartAvaliation(avaliationLikeCap, avaliationDislikeCap);
        
        gameObject.SetActive(false);
    }
}