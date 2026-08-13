using System.Collections;
using TMPro;
using UnityEngine;

public class OldAvaliationsAtualizator : MonoBehaviour
{
    private bool atualizateOldsAvaliations = true;
    private IEnumerator Start()
    {
        if (!atualizateOldsAvaliations)
            yield break;
        print("Atualizando Avaliações Antigas" + atualizateOldsAvaliations);
        print(GameController.Instance);
        print(GameController.Instance.LikeAndDislike);
        if (GameController.Instance.LikeAndDislike.likesIndexList.Count == 0)
            yield break;       
        for (int i = 0; i <= GameController.Instance.LikeAndDislike.likesIndexList.Count; i++)
        {
            TextMeshProUGUI likeText = GameController.Instance.LikeAndDislike.likesIndexList[i];
            if (likeText != null && i != GameController.Instance.LikeAndDislike.likesIndexList.Count)
            {
                likeText.text = $"Likes: {GameController.Instance.LikeAndDislike.likes.ToString("F0" + ((5.5f * i)))}";
            }
        }
        print("LikesDone");
        if (GameController.Instance.LikeAndDislike.dislikesIndexList.Count == 0)
            yield break;

        for (int i = 0; i <= GameController.Instance.LikeAndDislike.dislikesIndexList.Count; i++)
        {
            TextMeshProUGUI dislikeText = GameController.Instance.LikeAndDislike.dislikesIndexList[i];
            if (dislikeText != null && i != GameController.Instance.LikeAndDislike.dislikesIndexList.Count)
            {
                dislikeText.text = $"Dislikes: {GameController.Instance.LikeAndDislike.dislikes.ToString("F0" + ((1.5 * i)))}";
            }
        }
        print("DislikesDone");
        atualizateOldsAvaliations = false;
    }    
}