using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CommentsRandomizer : MonoBehaviour
{
    [SerializeField] private TypeOfPost typeOfPost;
    [SerializeField] private CommentsSO commentsSO;
    [SerializeField] private TextMeshProUGUI commentText;
    [SerializeField] private PostsMoneyScriptableObjects _config;
    public bool alreadySaved = false;
    public bool canAddComment = true;
    private PostIndexList _postIndexList;
    private int _commentIndex;   
    private void Start()
    {
        _postIndexList = PostIndexList.Instance;
        _config.newGameComments = false;
        if (canAddComment)
        {
            _postIndexList._alreadySavedComments.Add(alreadySaved);
            _postIndexList._commentsIndexTxtList.Add(_commentIndex);
        }
        _postIndexList._commentsRandomizerList.Add(this);       
        _postIndexList.commentsTxt.Add(commentText);         
        print(alreadySaved + "Before");     
        if (!alreadySaved)
        {
            if (typeOfPost == TypeOfPost.Image)
            {
                _commentIndex = Random.Range(0, commentsSO.comments.Length);
                print("Comment Index: " + _commentIndex);
                commentText.text = commentsSO.comments[_commentIndex];
            }
            /*  if (typeOfPost == TypeOfPost.Video)
                  commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
              if (typeOfPost == TypeOfPost.Music)
                  commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];*/
            alreadySaved = true;
        }       
        print(alreadySaved + "After");
    }   
}
