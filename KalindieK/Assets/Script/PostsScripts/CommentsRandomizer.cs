using TMPro;
using UnityEngine;

public class CommentsRandomizer : MonoBehaviour
{
    [SerializeField] private TypeOfPost typeOfPost;
    [SerializeField] private CommentsSO commentsSO;
    [SerializeField] private TextMeshProUGUI commentText;
    void Start()
    {
        if (typeOfPost == TypeOfPost.Image)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
        if (typeOfPost == TypeOfPost.Video)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
        if (typeOfPost == TypeOfPost.Music)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
    }     
}
