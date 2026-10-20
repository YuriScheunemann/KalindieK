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
        LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
        likeAndDislike.dislikesIndexList.Add(_dislikeText);
        _isAddedToList = true;
    }
}
