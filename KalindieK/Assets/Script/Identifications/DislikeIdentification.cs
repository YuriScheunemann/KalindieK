using TMPro;
using UnityEngine;

public class DislikeIdentification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dislikeText;

    void Start()
    {
        LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();

        likeAndDislike.dislikesIndexList.Add(dislikeText);
    }
}
