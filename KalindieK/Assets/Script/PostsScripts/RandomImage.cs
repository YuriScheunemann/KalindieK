using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class RandomImage : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Image postImage;
    [Header("ArraysSprite")]
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;

    [SerializeField] private PostsMoneyScriptableObjects _config;
    internal int ImageIndex;
    public bool isImageLoaded = false;
    [SerializeField] private GameObject _moneyBtn;

    private void Start()
    {
       /* bool _moneyBTN = _moneyBtn;
        yield return new WaitForSeconds(0.1f);*/
        print("RandomImage Start: " + isImageLoaded);
        if (!isImageLoaded)
        {
            _config.newGameImages = false;
            PostIndexList.Instance.imageScript.Add(this);
            PostIndexList.Instance.imageList.Add(postImage);
            PostIndexList.Instance.NewImage();
            isImageLoaded = true;
            PostIndexList.Instance.alreadyLoadedImage.Add(isImageLoaded);
        }
        if (_moneyBtn.activeSelf)
            gameObject.SetActive(false);
        else
            gameObject.SetActive(true);
        // yield return new WaitForSeconds(0.1f);
        /*  if (isImageLoaded == false)
          {
              print("saas");
              if (typeOfPost == TypeOfPost.Image)
              {
                  ImageIndex = Random.Range(0, _spriteImage.Length);
                  postImage.sprite = _spriteImage[ImageIndex];                
                  PostIndexList.Instance.imageIndexsList.Add(ImageIndex);               
                  //_imageIndexsList.Add(ImageIndex);
                  isImageLoaded = true;
              }
              if (typeOfPost == TypeOfPost.Video)
              {
                  ImageIndex = Random.Range(0, _spriteVideo.Length);
                  postImage.sprite = _spriteVideo[ImageIndex];
                  //PostIndexList.Instance.imageList.Add(postImage);
                  PostIndexList.Instance.imageIndexsList.Add(ImageIndex);                
                  //_imageIndexsList.Add(ImageIndex);
                  isImageLoaded = true;
              }
              if (typeOfPost == TypeOfPost.Music)
              {
                  ImageIndex = Random.Range(0, _spriteMusic.Length);
                  postImage.sprite = _spriteMusic[ImageIndex];
                  //PostIndexList.Instance.imageList.Add(postImage);
                  PostIndexList.Instance.imageIndexsList.Add(ImageIndex);             
                  // _imageIndexsList.Add(ImageIndex);
                  isImageLoaded = true;
              }
          }*/
    }
}