using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class AvaliationValues
{
    private List<TextMeshProUGUI> _likesIndexList = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> _dislikesIndexList = new List<TextMeshProUGUI>();
    private float _likesCap;
    private float _dislikesCap;
    public AvaliationValues(List<TextMeshProUGUI> likesIndexList, List<TextMeshProUGUI> dislikesIndexList)
    {
        _likesIndexList = likesIndexList;
        _dislikesIndexList = dislikesIndexList;
    }
    public List<TextMeshProUGUI> likesList { get => _likesIndexList; }
    public List<TextMeshProUGUI> dislikesList { get => _dislikesIndexList; }
}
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
    private float dislikePertick;
    public float dislikes;
    public float dislikesCap;   
    [Header("DislikeIndex")]
    public List<TextMeshProUGUI> dislikesIndexList = new List<TextMeshProUGUI>();

    [SerializeField] private PostButton postButton;
    //public UnityEvent<Publish>OnPublish;
    //public UnityEvent<Classe pura> Evento;
    public void ResetAndStartAvaliation(float newLikeCap, float newDislikeCap)
    {
        dislikesCap += newDislikeCap;
        dislikes = 0;
        likesCap += newLikeCap;
        likes = 0;
        likesTxt = likesIndexList[likesIndexList.Count - 1];
        dislikesTxt = dislikesIndexList[dislikesIndexList.Count - 1];
        UpdateUi();

        StartCoroutine(LikePerSecond());
        StartCoroutine(DislikePerSecond());       
    }  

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

    void SaveGameAvaliations()
    {

    }

    void LoadGameAvaliations()
    {

    }
}
