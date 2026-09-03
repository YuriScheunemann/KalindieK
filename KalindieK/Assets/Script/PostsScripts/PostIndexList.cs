using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PostIndexList : MonoBehaviour
{
    public static PostIndexList Instance;
    public List<Image> imageList = new List<Image>();
    public List<int> imageIndexsList = new List<int>();

    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;
    private void Awake()
    {
        Instance = this;
    }   
    public void LoadImages(Image image, int indexImage)
    {
        image.sprite = _spriteImage[indexImage];
    }
  
}
