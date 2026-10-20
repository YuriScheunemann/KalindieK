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
        LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
        likeAndDislike.likesIndexList.Add(_likeText);
        _isAddedToList = true;
    }
}