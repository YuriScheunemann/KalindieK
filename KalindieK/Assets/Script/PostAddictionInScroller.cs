using UnityEngine;

public class PostAddictionInScroller : MonoBehaviour
{
    public static PostAddictionInScroller Instance;
    [SerializeField] private GameObject PostBtn;
    private GameObject newPost;
    //RandomImage randomImage;
    //int imageIndex;
    /*private void Awake()
    {
        Instance = this;       
    }*/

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
        GameController.Instance.postCount++;
    }

    public void LoadPostsInScroller()
    {
        for(int i = 0; i < GameController.Instance.postCount; i++)
        {
            newPost = Instantiate(PostBtn);
            newPost.transform.SetParent(transform, false);
        }
    }
}
