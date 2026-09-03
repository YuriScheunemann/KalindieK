using System.IO;
using TMPro;
using UnityEngine;

[System.Serializable]
public class ViewInList
{
    public TextMeshProUGUI viewText;
    public bool isAddedToList;
    public ViewInList(TextMeshProUGUI viewTxt, bool isAddedToList)
    {
        viewText = viewTxt;
        this.isAddedToList = isAddedToList;
    }
    public TextMeshProUGUI ViewText { get => viewText; }
    public bool IsAddedToList { get => isAddedToList; }
}

public class ViewsIdentificator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _likeText;
    private bool _isAddedToList = false;

    void Start()
    {
        if (!_isAddedToList)
        {
            LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
            likeAndDislike.likesIndexList.Add(_likeText);
            GameController.Instance.OnSaveGame.AddListener(SaveGameViews);
            GameController.Instance.OnLoadGame.AddListener(LoadGameViews);
            _isAddedToList = true;
        }
    }

    private void SaveGameViews()
    {
        ViewInList viewInList = new ViewInList(_likeText, _isAddedToList);
        string json = JsonUtility.ToJson(viewInList);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameViews()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        ViewInList viewInList = JsonUtility.FromJson<ViewInList>(json);
        _likeText = viewInList.ViewText;
        _isAddedToList = viewInList.IsAddedToList;
    }
}

