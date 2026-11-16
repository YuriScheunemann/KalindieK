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
    public bool newGameImages;
   
    public PostThings(List<int> imageIndexsList, List<bool> postBtns, bool newGameImages)
    {
        this.imageIndexsList = imageIndexsList;
        this.postBtns = postBtns;
        this.newGameImages = newGameImages;
    }
    public List<int> indexList { get => imageIndexsList; }
    public List<bool> PostBtns { get => postBtns; }
    public bool NewGameImages { get => newGameImages; }
}

public class PostsLoad : MonoBehaviour
{
    [SerializeField] private PostIndexList postIndexList;
    [SerializeField] private PostsMoneyScriptableObjects _congfig;
    public List<TextMeshProUGUI> commentsTxt = new List<TextMeshProUGUI>();
    private IEnumerator Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameImage);
        yield return new WaitForSeconds(0.01f);
        LoadGameImage();
    }
    private void SaveGameImage()
    {
        PostThings imagePost = new PostThings(postIndexList.imageIndexsList, postIndexList.postBtns, _congfig.newGameImages);
        string json = JsonUtility.ToJson(imagePost);
        string path = Application.persistentDataPath + "/postLoad.json";
        File.WriteAllText(path, json);
    }
    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/postLoad.json");
        PostThings imagePost = JsonUtility.FromJson<PostThings>(json);
        _congfig.newGameImages = imagePost.NewGameImages;
        print("LoadGameImage: " + imagePost.imageIndexsList.Count);
        if (!_congfig.newGameImages)
        {
            for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
            {
                print(i + " LoadGameImage: " + postIndexList.imageIndexsList[i]);
                print("AAAAAAAAAAAAAAAAAAAA");

                int index = postIndexList.imageIndexsList[i];
                Image imageSprite = postIndexList.imageList[i];
                RandomImage randomImage = postIndexList.imageScript[i];
                postIndexList.LoadImages(imageSprite, index, randomImage);

            }
            for(int i = 0; i < postIndexList.postBtns.Count; i++)
            {
                
            }
        }
        
        _congfig.newGameImages = false;
        for (int i = 0; i < GameController.Instance.postCount; i++)
        {
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);
        }
    }
}
