using TMPro;
using UnityEngine;
public class CommentsRandomizer : MonoBehaviour
{
    [SerializeField] private TypeOfPost typeOfPost;
    [SerializeField] private CommentsSO commentsSO;
    [SerializeField] private TextMeshProUGUI commentText;
    [SerializeField] private PostsMoneyScriptableObjects _config;
    public bool alreadySaved = false;  
    private PostIndexList _postIndexList;
    private int _commentIndex;   
    private void Start()
    {
       _postIndexList = PostIndexList.Instance;
        _postIndexList._commentsRandomizerList.Add(this);
        _postIndexList.commentsTxt.Add(commentText);          
        _config.newGameComments = false;        
        if (!_config.newGameLoadPost)
            _postIndexList.PostLoadComments();        
        
        if (!alreadySaved)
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
            alreadySaved = true;
            _postIndexList._alreadySavedComments.Add(alreadySaved);
            _postIndexList._commentsIndexTxtList.Add(_commentIndex);
            _config.newGameLoadPost = false;
            _postIndexList.PostSave();
        }       
        print(alreadySaved + "After");
    }   
}
