using UnityEngine;
using TMPro;
using System.IO;

[System.Serializable]
public class LikeInList
{
    public TextMeshProUGUI likeText;
    public bool isAddedToList;
    public LikeInList(TextMeshProUGUI likeText, bool isAddedToList)
    {
        this.likeText = likeText;
        this.isAddedToList = isAddedToList;
    }
    public TextMeshProUGUI LikeText { get => likeText; }
    public bool IsAddedToList { get => isAddedToList; }
}

public class LikeIdentification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _likeText;
    private bool _isAddedToList = false;

    void Start()
    {       
        if (!_isAddedToList)
        {
            LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
            likeAndDislike.likesIndexList.Add(_likeText);            
            GameController.Instance.OnSaveGame.AddListener(SaveGameLikeIdentification);
            GameController.Instance.OnLoadGame.AddListener(LoadGameLikeIdentification);
            _isAddedToList = true;
        }
    }

    private void SaveGameLikeIdentification()
    {
        LikeInList bought = new LikeInList(_likeText, _isAddedToList);
        string json = JsonUtility.ToJson(bought);
        string path = Application.persistentDataPath + "/identificators.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameLikeIdentification()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/identificators.json");
        LikeInList bought = JsonUtility.FromJson<LikeInList>(json);
        _likeText = bought.LikeText;
        _isAddedToList = bought.IsAddedToList;
    }    
}