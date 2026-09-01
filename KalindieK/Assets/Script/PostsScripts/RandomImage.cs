using System.IO;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ImagePost
{
    private Image _spriteImage;
    
    public ImagePost(Image postImage)
    {
        _spriteImage = postImage;
       
    }
    public Image SpriteImage { get => _spriteImage; }
 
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
   

    void Start()
    {       
        if (typeOfPost == TypeOfPost.Image)
            postImage.sprite = _spriteImage[Random.Range(0, _spriteImage.Length)];

        if(typeOfPost == TypeOfPost.Video)
            postImage.sprite = _spriteVideo[Random.Range(0, _spriteVideo.Length)];
        if(typeOfPost == TypeOfPost.Music)
            postImage.sprite = _spriteMusic[Random.Range(0, _spriteMusic.Length)];
        
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
    }
    private void SaveGameUpgrades()
    {
        ImagePost imagePost = new ImagePost(postImage);
        string json = JsonUtility.ToJson(imagePost);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameUpgrades()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        ImagePost imagePost = JsonUtility.FromJson<ImagePost>(json);
        postImage = imagePost.SpriteImage;       
    }
}
