using TMPro;
using UnityEngine;
using System.Collections;
public class LikeAndDislike : MonoBehaviour
{
    public TextMeshProUGUI dislikesText;
    public float DislikesAndLikes;
    public float DislikesAndLikesCap;
    public float dislikeAndLikePerMoney = 1;
    public float dislikeAndLikePerSecond = 1f;
    public PostButton postButton;

    void Start()
    {
        DislikesAndLikes = 0;
        dislikesText.text = $"{DislikesAndLikes.ToString("F0")}";
    }

    void Update()
    {
        if (postButton.avaliationPerButton)
            StartCoroutine(DislikePerSecond());

    }
    IEnumerator DislikePerSecond()
    {
        float dislikeMax = DislikesAndLikesCap;
        if (DislikesAndLikes < dislikeMax && postButton.avaliationPerButton)
        {
            DislikesAndLikes += Time.deltaTime * dislikeAndLikePerMoney;
            DislikesAndLikes += Mathf.Min(dislikeAndLikePerMoney);
            dislikesText.text = $"{DislikesAndLikes.ToString("F0")}";
            yield return new WaitForSeconds(dislikeAndLikePerSecond);
        }
    }
}
