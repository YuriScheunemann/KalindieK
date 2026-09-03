using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]
public class PostThings
{
    public List<int> imageIndexsList = new List<int>();
    public List<bool> postBtns = new List<bool>();
    public PostThings(List<int> imageIndexsList, List<bool> postBtns/*, bool imageLoad*/)
    {
        this.imageIndexsList = imageIndexsList;
        this.postBtns = postBtns;
    }
    public List<int> indexList { get => imageIndexsList; }
    public List<bool> PostBtns { get => postBtns; }
}

public class PostsLoad : MonoBehaviour
{
    [SerializeField] private PostIndexList postIndexList;

    private IEnumerator Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameImage);
        yield return new WaitForSeconds(0.01f);
        LoadGameImage();
        
    }
    private void SaveGameImage()
    {
        PostThings imagePost = new PostThings(postIndexList.imageIndexsList, postIndexList.postBtns);
        string json = JsonUtility.ToJson(imagePost);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        PostThings imagePost = JsonUtility.FromJson<PostThings>(json);
        print("LoadGameImage: " + imagePost.imageIndexsList.Count);
        for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
        {
            print(i + " LoadGameImage: " + postIndexList.imageIndexsList[i]);
            print("AAAAAAAAAAAAAAAAAAAA");
            int index = postIndexList.imageIndexsList[i];
            Image imageSprite = postIndexList.imageList[i];
            RandomImage randomImage = postIndexList.imageScript[i];
            postIndexList.LoadImages(imageSprite,index, randomImage);           
        }
        for(int i = 0; i< GameController.Instance.postCount; i++)
        {
            postIndexList.postButtonList[i].gameObject.SetActive(postIndexList.postBtns[i]);
        }
    }
}
