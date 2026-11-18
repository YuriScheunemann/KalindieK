using System.Collections;
using System.Collections.Generic;
using System.IO;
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

    public PostThings(List<int> imageIndexsList, List<bool> postBtns, List<int> commentsIndexList, List<bool> alreadySavedComments, bool newGameImages)
    {
        this.imageIndexsList = imageIndexsList;
        this.postBtns = postBtns;
        this.commentsIndexList = commentsIndexList;
        this.alreadySavedComments = alreadySavedComments;
        this.newGameImages = newGameImages;
    }
    public List<int> indexList { get => imageIndexsList; }
    public List<bool> PostBtns { get => postBtns; }
    public List<int> CommentsIndexList { get => commentsIndexList; }
    public List<bool> AlreadySavedComments { get => alreadySavedComments; }
    public bool NewGameImages { get => newGameImages; }
}

public class PostsLoad : MonoBehaviour
{
    [SerializeField] private PostIndexList postIndexList;
    [SerializeField] private PostsMoneyScriptableObjects _congfig;
    [SerializeField] private CommentsSO commentsSO;
    bool _canSave;
    private IEnumerator Start()
    {
        if (_congfig.newGameComments)
            File.Delete(Application.persistentDataPath + "/postLoad.json");
        else
            LoadGameImage();
        yield return new WaitForSeconds(0.01f);
      /*  SaveGameImage();
        GameController.Instance.OnSaveGame.AddListener(SaveGameImage);*/
       
    }
    private void Update()
    {
        if (_canSave)
        {
            StartCoroutine(SaveComments());
        }

    }
    private void SaveGameImage()
    {
        PostThings imageAndCommentsPost = new PostThings(postIndexList.imageIndexsList, postIndexList.postBtns, postIndexList._commentsIndexTxtList, postIndexList._alreadySavedComments, _congfig.newGameImages);
        string json = JsonUtility.ToJson(imageAndCommentsPost);
        string path = Application.persistentDataPath + "/postLoad.json";
        File.WriteAllText(path, json);
    }
    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/postLoad.json");
        PostThings imageAndCommentsPost = JsonUtility.FromJson<PostThings>(json);
        _congfig.newGameImages = imageAndCommentsPost.NewGameImages;
        print("LoadGameImage: " + imageAndCommentsPost.imageIndexsList.Count);
        if (!_congfig.newGameImages && !_congfig.newGameComments)
        {
            postIndexList._commentsIndexTxtList = imageAndCommentsPost.CommentsIndexList;
            postIndexList._alreadySavedComments = imageAndCommentsPost.AlreadySavedComments;
            print("AlreadySavedCOMENTS: " + postIndexList._alreadySavedComments.Count);
            for (int i = 0; i < postIndexList.commentsTxt.Count; i++)
            {
                postIndexList._commentsRandomizerList[i].alreadySaved = postIndexList._alreadySavedComments[i];
                postIndexList._commentsRandomizerList[i].canAddComment = false;
                print("LoadGameCOMMENTSBOol: " + postIndexList._alreadySavedComments[i]);
                int index = postIndexList._commentsIndexTxtList[i];
                postIndexList.commentsTxt[i].text = commentsSO.comments[index];
                print("LoadGameCOMMENTSInt: " + postIndexList._commentsIndexTxtList[i]);
            }
            for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
            {
                int index = postIndexList.imageIndexsList[i];
                Image imageSprite = postIndexList.imageList[i];
                RandomImage randomImage = postIndexList.imageScript[i];
                postIndexList.LoadImages(imageSprite, index, randomImage);
            }

        }
        _congfig.newGameComments = false;
        _congfig.newGameImages = false;
        for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);
        }
    }
    private IEnumerator SaveComments()
    {
        _canSave = false;
        SaveGameImage();
        yield return new WaitForSeconds(3f);
        _canSave = true;
    }
}
