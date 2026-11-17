using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommentsRandomizer : MonoBehaviour
{
    [SerializeField] private TypeOfPost typeOfPost;
    [SerializeField] private CommentsSO commentsSO;
    [SerializeField] private TextMeshProUGUI commentText;
    public bool alreadySaved = false;
    public bool canAddComment = true;
    private PostIndexList _postIndexList;
    private int _commentIndex;
    private IEnumerator Start()
    {
        bool alreadySavedIE;
        bool canAddCommentIE = canAddComment;
        _postIndexList = PostIndexList.Instance;
        if (canAddCommentIE)
        {
            _postIndexList._alreadySavedComments.Add(alreadySaved);
            _postIndexList._commentsIndexTxtList.Add(_commentIndex);
        }
        _postIndexList._commentsRandomizerList.Add(this);       
        _postIndexList.commentsTxt.Add(commentText);         
        print(alreadySaved + "Before");
        yield return new WaitForSeconds(1f);
        alreadySavedIE = alreadySaved;
        if (!alreadySavedIE)
        {
            if (typeOfPost == TypeOfPost.Image)
            {
                _commentIndex = Random.Range(0, commentsSO.comments.Length);
                commentText.text = commentsSO.comments[_commentIndex];
            }
            /*  if (typeOfPost == TypeOfPost.Video)
                  commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
              if (typeOfPost == TypeOfPost.Music)
                  commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];*/
            alreadySavedIE = true;
            alreadySaved = alreadySavedIE;
        }       
        print(alreadySaved + "After");
    }
}
