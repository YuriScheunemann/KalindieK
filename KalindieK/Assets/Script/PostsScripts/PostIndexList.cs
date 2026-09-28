using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PostIndexList : MonoBehaviour
{
    [Header("Image")]
    public static PostIndexList Instance;
    public List<Image> imageList = new List<Image>();
    public List<int> imageIndexsList = new List<int>();
    public List<RandomImage> imageScript = new List<RandomImage>();
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;

    [Header("Btn")]
    public List<PostButton> postButtonList = new List<PostButton>();
    public List<bool> postBtns = new List<bool>();
    private void Awake()
    {
        Instance = this;
        print(postBtns.Count + "  postBtns.Count");
    }   
    public void LoadImages(Image image, int indexImage, RandomImage randomImage)
    {
        image.sprite = _spriteImage[indexImage];
        randomImage.isImageLoaded = true;
        print(image.sprite.name + "  Sprite");
        print(randomImage.isImageLoaded + "  bool");
    }
  
}
