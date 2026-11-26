using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class PostThings
{
    public List<int> imageIndexsList = new List<int>();
    public List<bool> postBtns = new List<bool>();
    public List<int> commentsIndexList = new List<int>();
    public List<bool> alreadySavedComments = new List<bool>();
    public bool newGameImages;
    public bool newGameLoadPost;
    public PostThings(List<int> imageIndexsList, List<bool> postBtns, List<int> commentsIndexList, List<bool> alreadySavedComments, bool newGameImages, bool newGameLoadPost)
    {
        this.imageIndexsList = imageIndexsList;
        this.postBtns = postBtns;
        this.commentsIndexList = commentsIndexList;
        this.alreadySavedComments = alreadySavedComments;
        this.newGameImages = newGameImages;
        this.newGameLoadPost = newGameLoadPost;
    }
    public List<int> indexList { get => imageIndexsList; }
    public List<bool> PostBtns { get => postBtns; }
    public List<int> CommentsIndexList { get => commentsIndexList; }
    public List<bool> AlreadySavedComments { get => alreadySavedComments; }
    public bool NewGameImages { get => newGameImages; }
    public bool NewGameLoadPost { get => newGameLoadPost; }
}

public class PostsLoad : MonoBehaviour
{
    public static PostsLoad Instance;
    [SerializeField] private PostIndexList postIndexList;
    [SerializeField] private PostsMoneyScriptableObjects _congfig;
    [SerializeField] private CommentsSO commentsSO;
    bool _canSave;
    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        postIndexList = PostIndexList.Instance;
        if (_congfig.newGameLoadPost)
        {
            File.Delete(Application.persistentDataPath + "/postLoad.json");
            /*
              postIndexList.imageIndexsList.Clear();
              postIndexList.postBtns.Clear();
              postIndexList._commentsIndexTxtList.Clear();
              postIndexList._alreadySavedComments.Clear();*/
        }
    }
    public void SaveGamePostThings()
    {
        PostThings imageAndCommentsPost = new PostThings(postIndexList.imageIndexsList, postIndexList.postBtns, postIndexList._commentsIndexTxtList, postIndexList._alreadySavedComments, _congfig.newGameImages, _congfig.newGameLoadPost);
        string json = JsonUtility.ToJson(imageAndCommentsPost);
        string path = Application.persistentDataPath + "/postLoad.json";
        File.WriteAllText(path, json);
    }
    public void LoadGameComments()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/postLoad.json");
        PostThings imageAndCommentsPost = JsonUtility.FromJson<PostThings>(json);
        _congfig.newGameLoadPost = imageAndCommentsPost.NewGameLoadPost;
        if (!_congfig.newGameComments)
        {
            postIndexList._commentsIndexTxtList = imageAndCommentsPost.CommentsIndexList;
            postIndexList._alreadySavedComments = imageAndCommentsPost.AlreadySavedComments;
            for (int i = 0; i < postIndexList.commentsTxt.Count; i++)
            {
                if (postIndexList._commentsRandomizerList.Count <= postIndexList._alreadySavedComments.Count)
                {
                    postIndexList._commentsRandomizerList[i].alreadySaved = postIndexList._alreadySavedComments[i];
                    Debug.LogWarning(postIndexList._alreadySavedComments[i] + " ALREADYSAVECOMMENTS");
                    if (postIndexList._alreadySavedComments[i] == true)
                    {
                        int index = postIndexList._commentsIndexTxtList[i];
                        postIndexList.commentsTxt[i].text = commentsSO.comments[index];
                    }
                }

            }
        }

    }
    public void LoadImages()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/postLoad.json");
        PostThings imageAndCommentsPost = JsonUtility.FromJson<PostThings>(json);
        _congfig.newGameLoadPost = imageAndCommentsPost.NewGameLoadPost;
        if (!_congfig.newGameImages)
        {
            postIndexList._alreadySavedComments = imageAndCommentsPost.AlreadySavedComments;
            for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
            {
                int index = postIndexList.imageIndexsList[i];
                Image imageSprite = postIndexList.imageList[i];
                RandomImage randomImage = postIndexList.imageScript[i];
                postIndexList.LoadImages(imageSprite, index, randomImage);
            }
        }
    }
    public void LoadBTNs()
    {
        for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            if (postIndexList.postBtns.Count <= i)
            {
                return;
            }
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);
            postIndexList.viewObject[i].SetActive(!postIndexList.postBtns[i]);
        }
    }
}