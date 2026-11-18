using TMPro;
using UnityEngine;

public class DislikeIdentification : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dislikeText;
    [SerializeField] private float avaliationLikeCap = 5.5f;
    [SerializeField] private float avaliationDislikeCap = 1.5f;

    void Start()
    {
        LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
        likeAndDislike.dislikesIndexList.Add(_dislikeText);

        if (likeAndDislike != null)
            likeAndDislike.ResetAndStartAvaliation(avaliationLikeCap, avaliationDislikeCap);
    }
}
