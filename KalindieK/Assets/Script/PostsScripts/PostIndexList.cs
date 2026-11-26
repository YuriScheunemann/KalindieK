using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PostIndexList : MonoBehaviour
{
    public static PostIndexList Instance;
    [SerializeField] private TypeOfPost typeOfPost;

    [Header("Image")]
    public List<bool> alreadyLoadedImage = new List<bool>();
    public List<Image> imageList = new List<Image>();
    public List<GameObject> imageGameObject = new List<GameObject>();
    public List<int> imageIndexsList = new List<int>();
    public List<RandomImage> imageScript = new List<RandomImage>();
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;
    [Header("Btn")]
    public List<PostButton> postButtonList = new List<PostButton>();
    public List<bool> postBtns = new List<bool>();
    [Header("Views")]
    public List<GameObject> viewObject = new List<GameObject>();
    [Header("Comments")]
    [SerializeField] private CommentsSO commentsSO;
    public List<TextMeshProUGUI> commentsTxt = new List<TextMeshProUGUI>();
    public List<int> _commentsIndexTxtList = new List<int>();
    public List<bool> _alreadySavedComments = new List<bool>();
    public List<CommentsRandomizer> _commentsRandomizerList = new List<CommentsRandomizer>();

    [SerializeField] private PostsLoad _postLoad;
    private void Awake()
    {
        Instance = this;
    }
    public void NewImage()
    {
        typeOfPost = (TypeOfPost)Random.Range(0, 1);
        if (typeOfPost == TypeOfPost.Image)
        {
            imageList[imageList.Count - 1].sprite = _spriteImage[Random.Range(0, _spriteImage.Length)];
            print(imageList[imageList.Count - 1].sprite.name + "  Sprite");
        }
        if (typeOfPost == TypeOfPost.Video)
        {
            imageList[imageList.Count - 1].sprite = _spriteVideo[Random.Range(0, _spriteVideo.Length)];
        }
        if (typeOfPost == TypeOfPost.Music)
        {
            imageList[imageList.Count - 1].sprite = _spriteMusic[Random.Range(0, _spriteMusic.Length)];
        }
    }
    public void LoadImages(Image image, int indexImage, RandomImage randomImage)
    {
        print(postButtonList.Count + " POSTBUTTONLISTCOUNT");
        print(postBtns.Count + " IMAGELISTCOUNT");
        image.sprite = _spriteImage[indexImage];
        randomImage.isImageLoaded = true;
        print(randomImage.isImageLoaded + "  isImageLoaded");
    }
    public void PostLoadComments()
    {
        _postLoad.LoadGameComments();
    }
    public void PostLoadImages()
    {
        _postLoad.LoadImages();
    }
    public void PostSave()
    {
        _postLoad.SaveGamePostThings();
    }
}
