using System.Collections;
using TMPro;
using UnityEngine;

public class OldAvaliationsAtualizator : MonoBehaviour
{
    private bool atualizateOldsAvaliations = true;
    private IEnumerator Start()
    {
        /*if (!atualizateOldsAvaliations)
            yield break;*/
        print("Atualizando Avaliações Antigas" + atualizateOldsAvaliations);        
        print("a" + GameController.Instance.LikeAndDislike);
        print("aa" + GameController.Instance.LikeAndDislike.likesIndexList);
        print("aaa" + GameController.Instance.LikeAndDislike.dislikesIndexList);
        print("AAAA" + GameController.Instance.UpgradeManager.AvaliationsOn);
        yield return new WaitUntil(() => GameController.Instance.LikeAndDislike.likesIndexList != null && GameController.Instance.LikeAndDislike.dislikesIndexList != null && atualizateOldsAvaliations && GameController.Instance.UpgradeManager.AvaliationsOn);
        /*if (GameController.Instance.LikeAndDislike.likesIndexList.Count == 0)
            yield break;     */  
        for (int i = 0; i <= GameController.Instance.LikeAndDislike.likesIndexList.Count; i++)
        {
            TextMeshProUGUI likeText = GameController.Instance.LikeAndDislike.likesIndexList[i];
            if (likeText != null && i != GameController.Instance.LikeAndDislike.likesIndexList.Count)
            {
                likeText.text = $"Likes: {GameController.Instance.LikeAndDislike.likes.ToString("Likes: " + "F0" + ((5.5f * i)))}";
            }
        }
        print("LikesDone");
       /* if (GameController.Instance.LikeAndDislike.dislikesIndexList.Count == 0)
            yield break;*/

        for (int i = 0; i <= GameController.Instance.LikeAndDislike.dislikesIndexList.Count; i++)
        {
            TextMeshProUGUI dislikeText = GameController.Instance.LikeAndDislike.dislikesIndexList[i];
            if (dislikeText != null && i != GameController.Instance.LikeAndDislike.dislikesIndexList.Count)
            {
                dislikeText.text = $"Dislikes: {GameController.Instance.LikeAndDislike.dislikes.ToString("Dislikes: " + "F0" + ((1.5 * i)))}";
            }
        }
        print("DislikesDone");
        atualizateOldsAvaliations = false;
      
    }    
}