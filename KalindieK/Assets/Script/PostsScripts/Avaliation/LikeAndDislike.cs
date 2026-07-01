using TMPro;
using UnityEngine;
using System.Collections;
public class LikeAndDislike : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dislikesText;
    [SerializeField] private TextMeshProUGUI likesText;
    public float Likes;
    public float LikesCap;
    public float Dislikes;
    public float DislikesCap;
    private float dislikePerSecond = 1;
    private float likePerSecond = 1;
    public PostButton postButton;

    void Start()
    {
        Dislikes = 0;
        Likes = 0;
        dislikesText.text = $"{Dislikes.ToString("F0")}";
        likesText.text = $"{Likes.ToString("F0")}";
    }

    void Update()
    {
        if (postButton.avaliationPerButton)
            StartCoroutine(DislikePerSecond());

    }
    IEnumerator DislikePerSecond()
    {
        float dislikeMax = DislikesCap;
        if (Dislikes < dislikeMax && postButton.avaliationPerButton)
        {
            Dislikes += Time.deltaTime * dislikePerSecond;
            Dislikes += Mathf.Min(dislikePerSecond);
            dislikesText.text = $"{Dislikes.ToString("F0")}";
            yield return new WaitForSeconds(dislikePerSecond);
        }
    }
}
