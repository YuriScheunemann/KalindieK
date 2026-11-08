using UnityEngine;

public class PostAddictionInScroller : MonoBehaviour
{
    public static PostAddictionInScroller Instance;
    [SerializeField] private GameObject PostBtn;
    private GameObject newPost;
    [Header("ViewSystem")]
    [SerializeField] private bool viewSystemActive = false;
    //RandomImage randomImage;
    //int imageIndex;
    /*private void Awake()
    {
        Instance = this;       
    }*/
    private void Start()
    {
        ViewsSystem viewsSystem = GameController.Instance.GetComponent<ViewsSystem>();
        UpgradeManager upgradeManager = GameController.Instance.GetComponent<UpgradeManager>();
        LikeAndDislike likeAndDislikeSystem = GameController.Instance.GetComponent<LikeAndDislike>();
        LoadPostsInScroller();
        if (viewSystemActive)
        {
            StartCoroutine(viewsSystem.activeViews());
            viewSystemActive = false;
        }
        if (upgradeManager.AvaliationsOn == true)
            StartCoroutine(likeAndDislikeSystem.avaliationValuesAtualization());
    }
    public void AddPostInScroller()
    {
        if (PostBtn == null)
        {
            Debug.LogError($"<color=red>Erro:</color> O Prefab 'PostBtn' não foi arrastado para o script em {gameObject.name}!");
            return;
        }
        newPost = Instantiate(PostBtn);
        newPost.transform.SetParent(transform, false);
        //randomImage = (RandomImage)newPost.GetComponentInChildren(typeof(RandomImage));
        //imageIndex++;
        //randomImage.Index(imageIndex);
        print(GameController.Instance.postCount + "     111111111111111111");
        GameController.Instance.NumberOfPosts(1);
    }

    private void LoadPostsInScroller()
    {
        for(int i = 0; i < GameController.Instance.postCount; i++)
        {
            newPost = Instantiate(PostBtn);
            newPost.transform.SetParent(transform, false);
        }
    }
}
