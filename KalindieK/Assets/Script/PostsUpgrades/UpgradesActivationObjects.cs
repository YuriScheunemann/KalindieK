using TMPro;
using UnityEngine;

public class UpgradesActivationObjects : MonoBehaviour
{
    [SerializeField] private GameObject comment;
    [SerializeField] private GameObject avaliationsObject;
    //[SerializeField] private LikeAndDislike avaliationsList;
    private LikeAndDislike avaliationsList;
    private bool commentsOn;
    private bool avaliationsOn;
    void Start()
    {
        avaliationsList = GameController.Instance.GetComponent<LikeAndDislike>();
        commentsOn = GameController.Instance.GetComponent<UpgradeManager>().AbaComentsOn;
        avaliationsOn = GameController.Instance.GetComponent<UpgradeManager>().AvaliationsOn;
    }
    private void OnEnable()
    {        
        if (commentsOn)
        {
            comment.SetActive(true);
            print("Aba Comentários ativada");
        }
        if (avaliationsOn)
        {
            avaliationsObject.SetActive(true);
            print("Aba Avaliações ativada");

            if (avaliationsList.likesIndexList.Count == 0)
                return;

            for (int i = 0; i < avaliationsList.likesIndexList.Count; i++)
            {
                TextMeshProUGUI likeText = avaliationsList.likesIndexList[i];
                if (likeText != null && i != avaliationsList.likesIndexList.Count)
                {
                    likeText.text = $"Likes: {avaliationsList.likes.ToString("N0" + ((5 * i)))}";
                }
            }
            if (avaliationsList.dislikesIndexList.Count == 0)
                return;

            for (int i = 0; i < avaliationsList.dislikesIndexList.Count; i++)
            {
                TextMeshProUGUI dislikeText = avaliationsList.dislikesIndexList[i];
                if (dislikeText != null && i != avaliationsList.dislikesIndexList.Count)
                {
                    dislikeText.text = $"Dislikes: {avaliationsList.dislikes.ToString("N0" + ((1.5 * i)))}";
                }
            }
        }
    }
}

