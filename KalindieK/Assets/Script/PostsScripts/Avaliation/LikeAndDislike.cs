using TMPro;
using UnityEngine;
using System.Collections;
public class LikeAndDislike : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dislikesTxt;
    [SerializeField] private TextMeshProUGUI likesTxt;
    public float likes;
    public float likesCap;
    public float dislikes;
    public float dislikesCap;
    private float dislikePertick = 1;
    private float likePertick = 1;
    public PostButton postButton;

    public float initialDislikesCap = 40f;

    public void ResetAndStartAvaliation(float novoCap)
    {
        GameObject dislikeTxtObject = GameObject.FindGameObjectWithTag("DislikeTxt");
        if (dislikeTxtObject != null)
        {
            dislikesTxt = dislikeTxtObject.GetComponent<TextMeshProUGUI>();
            dislikeTxtObject.tag = "Untagged";
        }
        else        
            dislikesTxt = GetComponentInChildren<TextMeshProUGUI>();
        
        if (dislikesTxt == null)        
            Debug.LogError("TextMeshProUGUI dislike não encontrado!");
        

        GameObject likeTxtObject = GameObject.FindGameObjectWithTag("LikeTxt"); 
        if (likeTxtObject != null) 
        {
            likesTxt = likeTxtObject.GetComponent<TextMeshProUGUI>();
            likeTxtObject.tag = "Untagged";
        }
        else        
            likesTxt = GetComponentInChildren<TextMeshProUGUI>();
        
        if (likeTxtObject == null)        
            Debug.LogError("TextMeshProUGUI like não encontrado!");
        
        dislikesCap += novoCap + initialDislikesCap;
        dislikes = 0;
        likesCap += novoCap + initialDislikesCap;
        likes = 0;
        UpdateUi();       

        StartCoroutine(AvaliationNumbersPerSecondRoutine());
        print("Dislikes resetados e coroutine iniciada!");
        initialDislikesCap = 0;
    }

    IEnumerator AvaliationNumbersPerSecondRoutine()
    {
        while (dislikes < dislikesCap)
        {
            //dislikes += dislikePertick;
            dislikePertick = dislikesCap / 10f;

            dislikes = Mathf.MoveTowards(dislikes, dislikesCap, dislikePertick * Time.deltaTime);

            if (dislikes > dislikesCap) dislikes = dislikesCap;

            UpdateUi();
            yield return null;
            // yield return new WaitForSeconds(viewPerSecond);
        }
    }

    void UpdateUi()
    {
        if (dislikesTxt != null)
            dislikesTxt.text = $"Dislikes: {dislikes.ToString("F0")}";
        if (likesTxt != null)
            likesTxt.text = $"Likes: {likes.ToString("F0")}";
    }
}
