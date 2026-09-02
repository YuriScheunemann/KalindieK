using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ImagePost
{  
    public List<int> _imageIndexsList = new List<int>();
    public ImagePost(List<int> _imageIndexsList)
    {        
        this._imageIndexsList = _imageIndexsList;
    }   
    public List<int> indexList { get => _imageIndexsList; }
}
public class RandomImage : MonoBehaviour
{
    private List<int> _imageIndexsList = new List<int>();
    [SerializeField] private TypeOfPost typeOfPost;
    [Header("Sprites")]
    [SerializeField] private Image postImage;

    [Header("ArraysSprite")]
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;
   
    private int ImageIndex;
    private bool isImageLoaded = false;

    private void Awake()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
    }
    void Start()
    {       
        //print(ImageIndex + "Image");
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
        ImagePost imagePost = new ImagePost(_imageIndexsList);
        string json = JsonUtility.ToJson(imagePost);        
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameUpgrades()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ImagePost imagePost = JsonUtility.FromJson<ImagePost>(json);
        isImageLoaded = true;
        _imageIndexsList = imagePost._imageIndexsList;
        for (int i = 0; i < _imageIndexsList.Count; i++)
        {
            ImageIndex = _imageIndexsList[i];
            postImage.sprite = _spriteImage[ImageIndex];
        }
    }
}