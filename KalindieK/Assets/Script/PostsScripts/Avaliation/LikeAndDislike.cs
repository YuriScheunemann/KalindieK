using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class AvaliationValues
{
    private List<TextMeshProUGUI> _likesIndexList = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> _dislikesIndexList = new List<TextMeshProUGUI>();
    private List<float> likeCapIndex = new List<float>();
    private List<float> dislikeCapIndex = new List<float>(); 
    private TextMeshProUGUI likesTxt;
    private TextMeshProUGUI dislikesTxt;
    public AvaliationValues(List<TextMeshProUGUI> likesIndexList, List<TextMeshProUGUI> dislikesIndexList, List<float> likeCapIndex, List<float> dislikeCapIndex)
    {
        _likesIndexList = likesIndexList;
        _dislikesIndexList = dislikesIndexList;
        this.likeCapIndex = likeCapIndex;
        this.dislikeCapIndex = dislikeCapIndex;
        
    }
    public List<TextMeshProUGUI> likesList { get => _likesIndexList; }
    public List<TextMeshProUGUI> dislikesList { get => _dislikesIndexList; }
    public List<float> LikeCapIndex { get => likeCapIndex; }
    public List<float> DislikeCapIndex { get => dislikeCapIndex; }
   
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
        GameController.Instance.OnSaveGame.AddListener(SaveGameAvaliations);
        GameController.Instance.OnLoadGame.AddListener(LoadGameAvaliations);
    }
    public void ResetAndStartAvaliation(float newLikeCap, float newDislikeCap)
    {
        dislikesCap += newDislikeCap;
        dislikes = 0;
        likesCap += newLikeCap;
        likes = 0;
        if (upgradeManager.AvaliationsOn == true)
        {
            dislikeCapIndex.Add(dislikesCap);
            likeCapIndex.Add(likesCap);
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
    public IEnumerator OldLikesUis()
    {
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < likesIndexList.Count; i++)
        {
            TextMeshProUGUI likeText = likesIndexList[i];
            float likeValueList = likeCapIndex[i];
            likeText.text = $"Likes: {likeValueList.ToString("F0")}";
        }

    }
    public IEnumerator OldDislikesUis()
    {
        yield return new WaitForSeconds(0.1f);
        for (int i = 0; i < dislikesIndexList.Count; i++)
        {
            TextMeshProUGUI dislikeText = dislikesIndexList[i];
            float dislikeValueList = dislikeCapIndex[i];
            dislikeText.text = $"Dislikes: {dislikeValueList.ToString("F0")}";
        }
    }
    void SaveGameAvaliations()
    {
        AvaliationValues avaliationValues = new AvaliationValues(likesIndexList, dislikesIndexList, likeCapIndex, dislikeCapIndex);
        string json = JsonUtility.ToJson(avaliationValues);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    void LoadGameAvaliations()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        AvaliationValues avaliationValues = JsonUtility.FromJson<AvaliationValues>(json);
        likesIndexList = avaliationValues.likesList;
        dislikesIndexList = avaliationValues.dislikesList;
        likeCapIndex = avaliationValues.LikeCapIndex;
        dislikeCapIndex = avaliationValues.DislikeCapIndex;
        StartCoroutine(OldLikesUis());
        StartCoroutine(OldDislikesUis());
    }
}