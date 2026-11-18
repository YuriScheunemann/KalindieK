using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/*[System.Serializable]
public class PostBtn
{
  
    public PostBtn()
    {
        
    }
   
}*/

public class PostButton : MonoBehaviour
{
    /*[Header("ScriptableObjects")]
    [SerializeField] private PostsMoneyScriptableObjects Configuration;*/

    [Header("OtherCodes")]
    private UpgradeManager upgradeManager;
    private ViewsSystem viewsSystem;
    private LikeAndDislike likeAndDislike;

    [Header("Booleans")]
    public bool viewsPerButton = false;
    bool actived;   
    [Header("Values")]
    [SerializeField] private float moneyWinPerButton;
    [SerializeField] private float viewsCap = 50f;
    [SerializeField] private float avaliationLikeCap = 5.5f;
    [SerializeField] private float avaliationDislikeCap = 1.5f;

    [Header("Sounds")]
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
    private Camera cam;

    [SerializeField] private ViewsIdentificator viewsIdentificator;
    [SerializeField] private PostsMoneyScriptableObjects activeConfig;

    [SerializeField] private GameObject commentBtn;
    [SerializeField] private GameObject avaliationObject;
    void Awake() 
    {
        /*GameController.Instance.OnSaveGame.AddListener(SaveGameImage);
        GameController.Instance.OnSaveGame.AddListener(LoadGameImage);*/
    }
    private void Start()
    {
        cam = Camera.main;
        listener = cam.GetComponent<AudioSource>();
        viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        PostIndexList.Instance.postButtonList.Add(this);
        PostIndexList.Instance.postBtns.Add(actived);
        if (viewsSystem == null)
            return;

        likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
        if (likeAndDislike == null)
            return;

        upgradeManager = GameController.Instance.GetComponent<UpgradeManager>();
        if (upgradeManager == null)
            return;
        //LoadGameImage();       
    }

    public void OnButtonDown()
    {       
        listener.PlayOneShot(clickSound);
        moneyWinPerButton = 12.5f;
        viewsIdentificator.Posted();
        GameController.Instance.StartUpdating(moneyWinPerButton);
        if(upgradeManager.AbaComentsOn)
            commentBtn.SetActive(true);
        if(upgradeManager.AvaliationsOn)
            avaliationObject.SetActive(true);

        if (viewsSystem != null)
            viewsSystem.StartCoroutine(viewsSystem.ResetAndStartViews(viewsCap));

       /* if (likeAndDislike != null)
            likeAndDislike.ResetAndStartAvaliation(avaliationLikeCap, avaliationDislikeCap);*/

        actived = false;
        gameObject.SetActive(actived);
    }
   /* private void SaveGameImage()
    {
        PostBtn postBtn = new PostBtn(postBtns);
        string json = JsonUtility.ToJson(postBtn);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        PostBtn postBtn = JsonUtility.FromJson<PostBtn>(json);
        postBtns = postBtn.PostBtns;
        for (int i = 0; i < postBtn.PostBtns.Count; i++)
        {
            
        }       
    }*/
}