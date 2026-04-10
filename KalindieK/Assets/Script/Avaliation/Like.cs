using System.Collections;
using TMPro;
using UnityEngine;
public class Like : MonoBehaviour
{
    public TextMeshProUGUI likesText;
    public float Likes;
    public float LikesCap;
    public float likePerMoney = 1;
    public float likeReductionPerSecond = 1f;
    public PostButton postButton;
    
    void Start()
    {
        Likes = 0;
        likesText.text = $"{Likes.ToString("F0")}";
    }

    void Update()
    {
        if (postButton.avaliationPerButton)
            StartCoroutine(LikePerSecond());
    }

    IEnumerator LikePerSecond()
    {
        float likeMax = LikesCap;
        if (Likes < likeMax && postButton.avaliationPerButton)
        {
            Likes += Time.deltaTime * likePerMoney;
            Likes += Mathf.Min(likePerMoney);
            likesText.text = $"{Likes.ToString("F0")}";
            yield return new WaitForSeconds(likeReductionPerSecond);
        }
        
    }
}
