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
    [SerializeField] private PostIndexList postIndexList;
    [SerializeField] private PostsMoneyScriptableObjects _congfig;
    [SerializeField] private CommentsSO commentsSO;
    bool _canSave;
    private void Start()
    {
        postIndexList = PostIndexList.Instance;
        if (_congfig.newGameLoadPost)
        {
            File.Delete(Application.persistentDataPath + "/postLoad.json");
            _congfig.newGameLoadPost = false;/*
            postIndexList.imageIndexsList.Clear();
            postIndexList.postBtns.Clear();
            postIndexList._commentsIndexTxtList.Clear();
            postIndexList._alreadySavedComments.Clear();*/
        }

        else
        {
            if (File.Exists(Application.persistentDataPath + "/postLoad.json"))
            {
                LoadGameImage();
                print("Arquivo de post carregado com sucesso!");
            }
            else
            {
                SaveGameImage();
                print("Arquivo de post criado com sucesso!");
            }
        }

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
        PostThings imageAndCommentsPost = new PostThings(postIndexList.imageIndexsList, postIndexList.postBtns, postIndexList._commentsIndexTxtList, postIndexList._alreadySavedComments, _congfig.newGameImages, _congfig.newGameLoadPost);
        string json = JsonUtility.ToJson(imageAndCommentsPost);
        string path = Application.persistentDataPath + "/postLoad.json";
        File.WriteAllText(path, json);
    }
    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/postLoad.json");
        PostThings imageAndCommentsPost = JsonUtility.FromJson<PostThings>(json);
        _congfig.newGameLoadPost = imageAndCommentsPost.NewGameLoadPost;
        if (!_congfig.newGameComments)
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
        }
        if (!_congfig.newGameImages)
        {
            postIndexList._alreadySavedComments = imageAndCommentsPost.AlreadySavedComments;
            print("AlreadySavedCOMENTS: " + postIndexList._alreadySavedComments.Count);
            for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
            {
                int index = postIndexList.imageIndexsList[i];
                Image imageSprite = postIndexList.imageList[i];
                RandomImage randomImage = postIndexList.imageScript[i];
                postIndexList.LoadImages(imageSprite, index, randomImage);
            }
        }
        StartCoroutine(LoadBTNs());
        /*for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            print(GameController.Instance.postCount + " POSTCOUNT");
            print(postIndexList.postButtonList.Count + " POSTBUTTONLISTCOUNT");
            print(postIndexList.postBtns.Count + " POSTBTNSCOUNTBOOL");
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);

            print("BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBLoadGamePOSTS: " + postIndexList.postBtns[i]);
        }*/
    }
    private IEnumerator LoadBTNs()
    {
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            print(GameController.Instance.postCount + " POSTCOUNT");
            print(postIndexList.postButtonList.Count + " POSTBUTTONLISTCOUNT");
            print(postIndexList.postBtns.Count + " POSTBTNSCOUNTBOOL");
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);
            print("BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBLoadGamePOSTS: " + postIndexList.postBtns[i]);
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
