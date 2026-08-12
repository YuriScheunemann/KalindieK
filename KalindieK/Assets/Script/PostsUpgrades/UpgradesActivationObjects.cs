using TMPro;
using UnityEngine;

public class UpgradesActivationObjects : MonoBehaviour
{
    [SerializeField] private GameObject comment;
     [SerializeField] private GameObject avaliationsObject;

    private void OnEnable()
    {
        if (GameController.Instance.UpgradeManager.AbaComentsOn)
        {
            comment.SetActive(true);            
        }       
        if (GameController.Instance.UpgradeManager.AvaliationsOn)
         {
             avaliationsObject.SetActive(true);
             print("Aba Patrocínios ativada" + avaliationsObject.name);

             if (GameController.Instance.LikeAndDislike.likesIndexList.Count == 0)
                 return;

             for (int i = 0; i < GameController.Instance.LikeAndDislike.likesIndexList.Count; i++)
             {
                 TextMeshProUGUI likeText = GameController.Instance.LikeAndDislike.likesIndexList[i];
                 if (likeText != null && i != GameController.Instance.LikeAndDislike.likesIndexList.Count)
                 {
                     likeText.text = $"Likes: {GameController.Instance.LikeAndDislike.likes.ToString("F0" + ((5 * i)))}";
                 }
             }
             if (GameController.Instance.LikeAndDislike.dislikesIndexList.Count == 0)
                 return;

             for (int i = 0; i < GameController.Instance.LikeAndDislike.dislikesIndexList.Count; i++)
             {
                 TextMeshProUGUI dislikeText = GameController.Instance.LikeAndDislike.dislikesIndexList[i];
                 if (dislikeText != null && i != GameController.Instance.LikeAndDislike.dislikesIndexList.Count)
                 {
                     dislikeText.text = $"Dislikes: {GameController.Instance.LikeAndDislike.dislikes.ToString("F0" + ((1.5 * i)))}";
                 }
             }
         }
     }
}


