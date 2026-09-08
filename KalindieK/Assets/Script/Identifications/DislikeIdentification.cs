using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class DislikeInList
{
    public TextMeshProUGUI dislikeText;
    public bool isAddedToList;
    public DislikeInList(TextMeshProUGUI dislikeText, bool isAddedToList)
    {        
        this.dislikeText = dislikeText;
        this.isAddedToList = isAddedToList;
    }   
    public TextMeshProUGUI DislikeText { get => dislikeText; }
    public bool IsAddedToList { get => isAddedToList; }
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
            GameController.Instance.OnSaveGame.AddListener(SaveGameDislikeIdentification);
            GameController.Instance.OnLoadGame.AddListener(LoadGameDislikeIdentification);
            _isAddedToList = true;
        }     
    }

    private void SaveGameDislikeIdentification()
    {
        DislikeInList bought = new DislikeInList(_dislikeText, _isAddedToList);
        string json = JsonUtility.ToJson(bought);
        string path = Application.persistentDataPath + "/identificators.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameDislikeIdentification()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/identificators.json");
        DislikeInList bought = JsonUtility.FromJson<DislikeInList>(json);
        _dislikeText = bought.DislikeText;
        _isAddedToList = bought.IsAddedToList;
    }
}
