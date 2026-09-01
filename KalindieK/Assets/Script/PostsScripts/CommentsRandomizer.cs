using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class CommentString
{
    private TextMeshProUGUI commentText;

    public CommentString(TextMeshProUGUI commentTxt)
    {
        commentText = commentTxt;
    }
    public TextMeshProUGUI CommentText { get => commentText; }
}
public class CommentsRandomizer : MonoBehaviour
{  
    [SerializeField] private TypeOfPost typeOfPost;
    [SerializeField] private CommentsSO commentsSO;
    [SerializeField] private TextMeshProUGUI commentText;
    void Start()
    {       
        if (typeOfPost == TypeOfPost.Image)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
        if (typeOfPost == TypeOfPost.Video)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
        if (typeOfPost == TypeOfPost.Music)
            commentText.text = commentsSO.comments[Random.Range(0, commentsSO.comments.Length)];
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
    }
    private void SaveGameUpgrades()
    {
        CommentString commentString = new CommentString(commentText);
        string json = JsonUtility.ToJson(commentString);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameUpgrades()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        CommentString commentString = JsonUtility.FromJson<CommentString>(json);
        commentText = commentString.CommentText;
    }
}
