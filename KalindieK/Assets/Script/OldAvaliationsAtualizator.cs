using TMPro;
using UnityEngine;

public class OldAvaliationsAtualizator : MonoBehaviour
{
    private bool atualizateOldsAvaliations = true;
    private void OnEnable()
    {
        if (atualizateOldsAvaliations == false)
            return;

        if (GameController.Instance.LikeAndDislike.likesIndexList.Count == 0)
            return;       
        for (int i = 0; i <= GameController.Instance.LikeAndDislike.likesIndexList.Count; i++)
        {
            TextMeshProUGUI likeText = GameController.Instance.LikeAndDislike.likesIndexList[i];
            if (likeText != null && i != GameController.Instance.LikeAndDislike.likesIndexList.Count)
            {
                likeText.text = $"Likes: {GameController.Instance.LikeAndDislike.likes.ToString("F0" + ((5.5f * i)))}";
            }
        }
        if (GameController.Instance.LikeAndDislike.dislikesIndexList.Count == 0)
            return;

        for (int i = 0; i <= GameController.Instance.LikeAndDislike.dislikesIndexList.Count; i++)
        {
            TextMeshProUGUI dislikeText = GameController.Instance.LikeAndDislike.dislikesIndexList[i];
            if (dislikeText != null && i != GameController.Instance.LikeAndDislike.dislikesIndexList.Count)
            {
                dislikeText.text = $"Dislikes: {GameController.Instance.LikeAndDislike.dislikes.ToString("F0" + ((1.5 * i)))}";
            }
        }
        atualizateOldsAvaliations = false;
    }
}