using UnityEngine;
using UnityEngine.UI;

public class RandomImage : MonoBehaviour
{
    [SerializeField] private TypeOfPost typeOfPost;
    [Header("Sprites")]
    [SerializeField] private Image postImage;
    [Header("ArraysSprite")]
    [SerializeField] private Sprite[] _spriteImage;
    [SerializeField] private Sprite[] _spriteVideo;
    [SerializeField] private Sprite[] _spriteMusic;
    private int _imageIndex = 0;
    [SerializeField] private PostsMoneyScriptableObjects _config;    
    public bool isImageLoaded = false;
    [SerializeField] private GameObject _moneyBtn;

    private void Start()
    {
        PostIndexList.Instance.imageScript.Add(this);
        PostIndexList.Instance.imageList.Add(postImage);
        PostIndexList.Instance.imageGameObject.Add(gameObject);
        if (!_config.newGameImages)
            PostIndexList.Instance.PostLoadImages();            
        
        else
            _config.newGameImages = false;        
        
        if (!isImageLoaded)
        {                      
            NewImage();
            isImageLoaded = true;
            PostIndexList.Instance.alreadyLoadedImage.Add(isImageLoaded);
            PostIndexList.Instance.PostSave();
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
    public void NewImage()
    {
        typeOfPost = (TypeOfPost)Random.Range(0, 1);
        if (typeOfPost == TypeOfPost.Image)
        {
            _imageIndex = Random.Range(0, _spriteImage.Length);
            postImage.sprite = _spriteImage[_imageIndex];
            PostIndexList.Instance.imageIndexsList.Add(_imageIndex);
        }
       /* if (typeOfPost == TypeOfPost.Video)
        {
            imageList[imageList.Count - 1].sprite = _spriteVideo[Random.Range(0, _spriteVideo.Length)];
        }
        if (typeOfPost == TypeOfPost.Music)
        {
            imageList[imageList.Count - 1].sprite = _spriteMusic[Random.Range(0, _spriteMusic.Length)];
        }*/
    }
}