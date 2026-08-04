using TMPro;
using UnityEngine;
using System.Collections;
using System;
public class LikeAndDislike : MonoBehaviour
{
    [Header("Like")]
    private TextMeshProUGUI likesTxt;
    public float likes;
    public float likesCap;
    private float likePertick = 1;
    [Header("LikeIndex")]
    private GameObject[] likesIndex;

    [Header("Dislike")]
    private TextMeshProUGUI dislikesTxt;   
    public float dislikes;
    public float dislikesCap;
    private float dislikePertick = 1;   
    public float initialDislikesCap = 40f;
    [Header("DislikeIndex")]
    private GameObject[] dislikesIndex;

    public PostButton postButton;
    public void ResetAndStartAvaliation(float novoCap)
    {
        //GameObject dislikeTxtObject = GameObject.FindGameObjectWithTag("DislikeTxt");
        GameObject dislikeTxtObject = GameObjectWithTag("DislikeTxt");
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

        StartCoroutine(LikePerSecond());
        StartCoroutine(DislikePerSecond());
        print("Dislikes resetados e coroutine iniciada!");
        initialDislikesCap = 0;
    }

    private GameObject GameObjectWithTag(string v)
    {
        throw new NotImplementedException();
    }

    /* IEnumerator AvaliationNumbersPerSecondRoutine()
     {
         while (dislikes < dislikesCap)
         {           
             dislikePertick = dislikesCap / 10f;

             dislikes = Mathf.MoveTowards(dislikes, dislikesCap, dislikePertick * Time.deltaTime);

             if (dislikes > dislikesCap) dislikes = dislikesCap;

             UpdateUi(); 
             yield return null;           
         }

         while (likes < likesCap)
         {          
             likePertick = likesCap / 10f;
             likes = Mathf.MoveTowards(likes, likesCap, likePertick * Time.deltaTime);
             if (likes > likesCap) likes = likesCap;
             UpdateUi(); 
             yield return null;           
         }
     }*/

    IEnumerator LikePerSecond()
    {
        while (likes < likesCap)
        {          
            likePertick = likesCap / 10f;
            likes = Mathf.MoveTowards(likes, likesCap, likePertick * Time.deltaTime);
            if (likes > likesCap) likes = likesCap;
            UpdateUi(); 
            yield return null;           
        }
    }
    IEnumerator DislikePerSecond()
    {
        while (dislikes < dislikesCap)
        {           
            dislikePertick = dislikesCap / 10f;
            dislikes = Mathf.MoveTowards(dislikes, dislikesCap, dislikePertick * Time.deltaTime);
            if (dislikes > dislikesCap) dislikes = dislikesCap;
            UpdateUi(); 
            yield return null;           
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
