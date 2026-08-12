using UnityEngine;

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
    [SerializeField] private float avaliationCap = 4f;

  
    [Header("GameObjects")]
    [SerializeField] private GameObject Like;
    [SerializeField] private GameObject Dislike;


    private void Start()
    {       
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
        moneyWinPerButton = 12.5f;
        print("Money win per button: " + moneyWinPerButton);
        GameController.Instance.StartUpdating(Configuration, moneyWinPerButton);       

        if (viewsSystem != null)
            viewsSystem.ResetAndStartViews(viewsCap);
       
        /*if (likeAndDislike != null && upgradeManager.AvaliationsOn == true)
            likeAndDislike.ResetAndStartAvaliation(avaliationCap);*/
        
        gameObject.SetActive(false);
    }
}