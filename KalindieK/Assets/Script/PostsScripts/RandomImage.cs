using System.Collections;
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

    internal int ImageIndex;
    public bool isImageLoaded = false;
   
    IEnumerator Start()
    {
        PostIndexList.Instance.imageScript.Add(this);
        PostIndexList.Instance.imageList.Add(postImage);
        print(isImageLoaded);
        yield return new WaitForSeconds(0.1f);
        if (isImageLoaded == false)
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
        }
    }   
}