using TMPro;
using UnityEngine;
using System.Collections;
using System;
using UnityEngine.Events;
using JetBrains.Annotations;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;

/*public class Publish
{
    private TMP_Text _likes;
    private TMP_Text _dislikes;
    public Publish(TMP_Text likes, TMP_Text dislikes)
    {
        _likes = likes;
        _dislikes = dislikes;
    }
    public TMP_Text Likes { get => _likes; }
    public TMP_Text Dislikes { get => _dislikes; }
}*/
public class LikeAndDislike : MonoBehaviour
{
    [Header("Like")]
    private TextMeshProUGUI likesTxt;
    public float likes;
    public float likesCap = 1;
    private float likePertick = 1;
    [Header("LikeIndex")]
    public List<TextMeshProUGUI> likesIndexList = new List<TextMeshProUGUI>();

    [Header("Dislike")]
    private TextMeshProUGUI dislikesTxt;
    public float dislikes;
    public float dislikesCap;
    private float dislikePertick = 1;
    public float initialDislikesCap = -2f;
    [Header("DislikeIndex")]
    public List<TextMeshProUGUI> dislikesIndexList = new List<TextMeshProUGUI>();

    [Header("UnityEvents")]

    public PostButton postButton;
    //public UnityEvent<Publish>OnPublish;
    //public UnityEvent<Classe pura> Evento;
    public void ResetAndStartAvaliation(float novoCap)
    {
        if (likesIndexList.Count == 0)
            return;

        for (int i = 0; i < likesIndexList.Count; i++)
        {
            TextMeshProUGUI likeText = likesIndexList[i];
            if (likeText != null && i != likesIndexList.Count)
            {
                likeText.text = $"Likes: {likes.ToString("N0" + ((5 * i)))}";
            }
        }
        if (likesIndexList.Count == 0)
            return;

        for (int i = 0; i < dislikesIndexList.Count; i++)
        {
            TextMeshProUGUI dislikeText = dislikesIndexList[i];
            if (dislikeText != null && i != dislikesIndexList.Count)
            {
                dislikeText.text = $"Dislikes: {dislikes.ToString("N0" + ((1.5 * i)))}";
            }
        }

        /* Publish publish = new Publish(likesTxt, dislikesTxt);
         OnPublish.Invoke(publish);*/
        //GameObject dislikeTxtObject = GameObject.FindGameObjectWithTag("DislikeTxt");

        /* if (dislikeTxtObject != null)
         {
             dislikesTxt = dislikeTxtObject.GetComponent<TextMeshProUGUI>();
             dislikeTxtObject.tag = "Untagged";
         }
         else        
             dislikesTxt = GetComponentInChildren<TextMeshProUGUI>();

         if (dislikesTxt == null)        
             Debug.LogError("TextMeshProUGUI dislike não encontrado!");


         //GameObject likeTxtObject = GameObject.FindGameObjectWithTag("LikeTxt"); 
         if (likeTxtObject != null) 
         {
             likesTxt = likeTxtObject.GetComponent<TextMeshProUGUI>();
             likeTxtObject.tag = "Untagged";
         }
         else        
             likesTxt = GetComponentInChildren<TextMeshProUGUI>();

         if (likeTxtObject == null)        
             Debug.LogError("TextMeshProUGUI like não encontrado!");*/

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
