using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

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
    private UpgradeManager upgradeManager;
    [Header("Like")]
    private TextMeshProUGUI likesTxt;
    public float likes;
    public float likesCap = 1;
    private float likePertick = 1;
    [Header("LikeIndex")]
    public List<TextMeshProUGUI> likesIndexList = new List<TextMeshProUGUI>();
    public List<float> likeCapIndex = new List<float>();
    [Header("Dislike")]
    private TextMeshProUGUI dislikesTxt;
    private float dislikePertick;
    public float dislikes;
    public float dislikesCap;
    [Header("DislikeIndex")]
    public List<TextMeshProUGUI> dislikesIndexList = new List<TextMeshProUGUI>();
    public List<float> dislikeCapIndex = new List<float>();

    [SerializeField] private PostButton postButton;
    //public UnityEvent<Publish>OnPublish;
    //public UnityEvent<Classe pura> Evento;
    private void Start()
    {
        upgradeManager = GetComponent<UpgradeManager>();
    }
    public void ResetAndStartAvaliation(float newLikeCap, float newDislikeCap)
    {
        dislikesCap += newDislikeCap;
        dislikes = 0;
        likesCap += newLikeCap;
        likes = 0;
        if (upgradeManager.AvaliationsOn == true)
        {
            likesTxt = likesIndexList[likesIndexList.Count - 1];
            dislikesTxt = dislikesIndexList[dislikesIndexList.Count - 1];
            UpdateUi();

            StartCoroutine(LikePerSecond());
            StartCoroutine(DislikePerSecond());
        }
        else
        {
            dislikeCapIndex.Add(dislikesCap);
            likeCapIndex.Add(likesCap);
        }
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
    public void OldAvaliationUis()
    {
        print("OldAvaliationUis");
        for (int i = 0; i > likesIndexList.Count; i++)
        {
            print(i + "sada");
            TextMeshProUGUI likeText = likesIndexList[i];
            float likeValueList = likeCapIndex[i];
            print(likeText + "aaaa");
            print(likeValueList + "aabbbaa");
            likeText.text = $"Likes: {likeValueList.ToString("F0")}";
            /*if (likeText != null && i > 0)
            {
                float likeValue = likesCap / i;
                likeText.text = $"Likes: {likeValue.ToString("F0")}";
                print(likeText.text + i + "sdfsdfsfs");
            }
            if (likeText != null && i == 0)
            {
                float likeValue = 5.5f;
                likeText.text = $"Likes: {likeValue.ToString("F0")}";
                print(likeText.text + i + "sdfsdfsfs");
            }*/
        }
        for (int i = 0; i > dislikesIndexList.Count; i++)
        {

            TextMeshProUGUI dislikeText = dislikesIndexList[i];
            float dislikeValueList = dislikeCapIndex[i];
            print(dislikeText + "baaa");
            print(dislikeValueList + "aaaabb");
            dislikeText.text = $"Likes: {dislikeValueList.ToString("F0")}";
            /*  if (dislikeText != null && i > 0)
              {
                  float dislikeValue = dislikesCap / i;
                  dislikeText.text = $"Dislikes: {dislikeValue.ToString("F0")}";
                  print(dislikeText.text + i + "sdfsdfsfs");
              }
              if (dislikeText != null && i == 0)
              {
                  float dislikeValue = 1.5f;
                  dislikeText.text = $"Dislikes: {dislikeValue.ToString("F0")}";
                  print(dislikeText.text + i + "sdfsdfsfs");
              }*/

        }
    }

    void SaveGameAvaliations()
    {

    }

    void LoadGameAvaliations()
    {

    }
}
