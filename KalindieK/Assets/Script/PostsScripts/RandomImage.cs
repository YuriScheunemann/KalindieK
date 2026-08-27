using UnityEngine;
using UnityEngine.UI;
public class ImagePost
{
    private Sprite _spriteImage;
    private Sprite _spriteVideo;
    private Sprite _spriteMusic;
    public ImagePost(Sprite spriteImage, Sprite spriteVideo, Sprite spriteMusic)
    {
        _spriteImage = spriteImage;
        _spriteVideo = spriteVideo;
        _spriteMusic = spriteMusic;
    }
    public Sprite SpriteImage { get => _spriteImage; }
    public Sprite SpriteVideo { get => _spriteVideo; }
    public Sprite SpriteMusic { get => _spriteMusic; }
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
    }
}
