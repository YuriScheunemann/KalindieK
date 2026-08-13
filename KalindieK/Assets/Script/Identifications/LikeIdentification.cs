using UnityEngine;
using TMPro;
using System.IO;

public class LikeInList
{
    private TextMeshProUGUI _likeText;
    private bool _isAddedToList;
    public LikeInList(TextMeshProUGUI likeText, bool isAddedToList)
    {
        _likeText = likeText;
        _isAddedToList = isAddedToList;
    }
    public TextMeshProUGUI LikeText { get => _likeText; }
    public bool IsAddedToList { get => _isAddedToList; }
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
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameLikeIdentification()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        LikeInList bought = JsonUtility.FromJson<LikeInList>(json);
        _likeText = bought.LikeText;
        _isAddedToList = bought.IsAddedToList;
    }
}