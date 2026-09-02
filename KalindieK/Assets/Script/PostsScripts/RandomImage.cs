using System.IO;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ImagePost
{  
    public int imageIndex;
    public ImagePost(int imageIndex)
    {        
        this.imageIndex = imageIndex;
    }   
    public int ImageIndex { get => imageIndex; }
}
public class RandomImage : MonoBehaviour
{   
    [SerializeField] private TypeOfPost typeOfPost;
    [Header("Sprites")]
    [SerializeField] private Image postImage;

    [Header("ArraysSprite")]
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;
   
    private int ImageIndex;
    private bool isImageLoaded = false;

    void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
        print(ImageIndex + "Image");
        if (!isImageLoaded)
        {
            if (typeOfPost == TypeOfPost.Image)
            {
                ImageIndex = Random.Range(0, _spriteImage.Length);
                postImage.sprite = _spriteImage[ImageIndex];
            }
            if (typeOfPost == TypeOfPost.Video)
            {
                ImageIndex = Random.Range(0, _spriteVideo.Length);
                postImage.sprite = _spriteVideo[ImageIndex];
            }
            if (typeOfPost == TypeOfPost.Music)
            {
                ImageIndex = Random.Range(0, _spriteMusic.Length);
                postImage.sprite = _spriteMusic[ImageIndex];
            }
        }      
    }
    private void SaveGameUpgrades()
    {
        ImagePost imagePost = new ImagePost(ImageIndex);
        string json = JsonUtility.ToJson(imagePost);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameUpgrades()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ImagePost imagePost = JsonUtility.FromJson<ImagePost>(json);
        isImageLoaded = true;
        ImageIndex = imagePost.ImageIndex;
        postImage.sprite = _spriteImage[ImageIndex];
    }
}
