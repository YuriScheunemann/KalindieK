using System.Collections;
using TMPro;
using UnityEngine;
public class Dislike : MonoBehaviour
{
    public TextMeshProUGUI dislikesText;
    public float Dislikes;
    public float DislikesCap;
    public float dislikePerMoney = 1;
    public float dislikeReductionPerSecond = 1f;
    public PostButton postButton;
   
    void Start()
    {
        Dislikes = 0;
        dislikesText.text = $"{Dislikes.ToString("F0")}";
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
            Dislikes += Time.deltaTime * dislikePerMoney;
            Dislikes += Mathf.Min(dislikePerMoney);
            dislikesText.text = $"{Dislikes.ToString("F0")}";
            yield return new WaitForSeconds(dislikeReductionPerSecond);
        }       
    }
}
