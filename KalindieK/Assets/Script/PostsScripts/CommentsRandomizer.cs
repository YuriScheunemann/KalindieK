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
       // _postIndexList = PostIndexList.Instance;
        PostIndexList.Instance._commentsRandomizerList.Add(this);
        PostIndexList.Instance.commentsTxt.Add(commentText);
        _config.newGameComments = false;
        if (canAddComment)
        {
            PostIndexList.Instance._alreadySavedComments.Add(alreadySaved);
            PostIndexList.Instance._commentsIndexTxtList.Add(_commentIndex);
        }           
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
