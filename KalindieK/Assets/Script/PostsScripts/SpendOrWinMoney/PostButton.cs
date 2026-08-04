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
    //public bool avaliationPerButton = false;

    [Header("Values")]
    [SerializeField] private float moneyWinPerButton;
    [SerializeField] private float viewsCap = 50f;
    [SerializeField] private float avaliationCap = 20f;

    [Header("IndexBeforeAvaliationUpgrade")]
    private float[] LikesValues;
    [SerializeField] private int indexLike;
    private float[] DislikesValues;
    [SerializeField] private int indexDislike;

    /*[Header("GameObjects")]
    [SerializeField] private GameObject likeAndDislikeObject;*/


    private void Start()
    {       
        viewsSystem = FindFirstObjectByType<ViewsSystem>();
        if (viewsSystem == null)
             return;
        
        likeAndDislike = FindFirstObjectByType<LikeAndDislike>();
        if (likeAndDislike == null)
             return;

        upgradeManager = FindFirstObjectByType<UpgradeManager>();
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
       // avaliationPerButton = true;
       if(upgradeManager.AvaliationsOn == false)
       {
            indexDislike++;
            indexLike++;
       }
        if (likeAndDislike != null && upgradeManager.AvaliationsOn == true)
            likeAndDislike.ResetAndStartAvaliation(avaliationCap);
        
       
        //if(upgradeManager.AvaliationsOn == true)
        // likeAndDislikeObject.SetActive(true);

        gameObject.SetActive(false);
    }
}