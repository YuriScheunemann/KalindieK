using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class UpgradesActivationObjects : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    [SerializeField] private GameObject avaliationsObject;
    //[SerializeField] private LikeAndDislike avaliationsList;
    private bool UpgradeBools;
    bool commentsOn;
   
    void Start()
    {
        
         
    }

    private void OnEnable()
    {        
        if (UpgradeBools)
        {
            comment.SetActive(true);
            print("Aba Comentários ativada");
        }
        if (GameController.Instance.UpgradeManager)
        {
            avaliationsObject.SetActive(true);
            print("Aba Avaliações ativada");

            if (GameController.Instance.LikeAndDislike.likesIndexList.Count == 0)
                return;

            for (int i = 0; i < GameController.Instance.LikeAndDislike.likesIndexList.Count; i++)
            {
                TextMeshProUGUI likeText = GameController.Instance.LikeAndDislike.likesIndexList[i];
                if (likeText != null && i != GameController.Instance.LikeAndDislike.likesIndexList.Count)
                {
                    likeText.text = $"Likes: {GameController.Instance.LikeAndDislike.likes.ToString("N0" + ((5 * i)))}";
                }
            }
            if (GameController.Instance.LikeAndDislike.dislikesIndexList.Count == 0)
                return;

            for (int i = 0; i < GameController.Instance.LikeAndDislike.dislikesIndexList.Count; i++)
            {
                TextMeshProUGUI dislikeText = GameController.Instance.LikeAndDislike.dislikesIndexList[i];
                if (dislikeText != null && i != GameController.Instance.LikeAndDislike.dislikesIndexList.Count)
                {
                    dislikeText.text = $"Dislikes: {GameController.Instance.LikeAndDislike.dislikes.ToString("N0" + ((1.5 * i)))}";
                }
            }
        }
    }
}

