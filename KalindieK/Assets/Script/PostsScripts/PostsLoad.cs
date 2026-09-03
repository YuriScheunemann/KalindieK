using UnityEngine;
using System.Collections.Generic;
using System.IO;
using UnityEngine.UI;

[System.Serializable]
public class ImagePost
{
    public List<int> imageIndexsList = new List<int>();
    public ImagePost(List<int> imageIndexsList/*, bool imageLoad*/)
    {
        this.imageIndexsList = imageIndexsList;
    }
    public List<int> indexList { get => imageIndexsList; }
}

public class PostsLoad : MonoBehaviour
{
    [SerializeField] private PostIndexList postIndexList;

    private void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameImage);
        LoadGameImage();
    }
    private void SaveGameImage()
    {
        ImagePost imagePost = new ImagePost(postIndexList.imageIndexsList);
        string json = JsonUtility.ToJson(imagePost);
        string path = Application.persistentDataPath + "/post.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameImage()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/post.json");
        ImagePost imagePost = JsonUtility.FromJson<ImagePost>(json);
        
        for (int i = 0; i < postIndexList.imageIndexsList.Count; i++)
        {
            int index = postIndexList.imageIndexsList[i];
            Image imageSprite = postIndexList.imageList[i];
            postIndexList.LoadImages(imageSprite,index);           
        }
    }
}
