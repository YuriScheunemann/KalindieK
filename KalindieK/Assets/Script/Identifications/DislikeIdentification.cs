using System.IO;
using TMPro;
using UnityEngine;

public class DislikeInList
{
    private bool _isAddedToList;
    public DislikeInList(bool isAddedToList)
    {        
        _isAddedToList = isAddedToList;
    }   
    public bool IsAddedToList { get => _isAddedToList; }
}

public class DislikeIdentification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dislikeText;
    private bool _isAddedToList = false;
    void Start()
    {
        if (!_isAddedToList)
        {
            LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
            likeAndDislike.dislikesIndexList.Add(_dislikeText);
            _isAddedToList = true;
            GameController.Instance.OnSaveGame.AddListener(SaveGameDislikeIdentification);
            GameController.Instance.OnLoadGame.AddListener(LoadGameDislikeIdentification);
        }     
    }

    private void SaveGameDislikeIdentification()
    {
        DislikeInList bought = new DislikeInList(_isAddedToList);
        string json = JsonUtility.ToJson(bought);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameDislikeIdentification()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        DislikeInList bought = JsonUtility.FromJson<DislikeInList>(json);        
        _isAddedToList = bought.IsAddedToList;
    }
}
