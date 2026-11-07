using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class AvaliationValues
{
    public List<float> likeCapIndex = new List<float>();
    public List<float> dislikeCapIndex = new List<float>();
    public bool avaliationSave;
    public bool firstAfterNewGame;
    public AvaliationValues(List<float> likeCapIndex, List<float> dislikeCapIndex, bool avaliationSave, bool firstAfterNewGame)
    {
        this.likeCapIndex = likeCapIndex;
        this.dislikeCapIndex = dislikeCapIndex;
        this.avaliationSave = avaliationSave;
        this.firstAfterNewGame = firstAfterNewGame;
    }
    public List<float> LikeCapIndex { get => likeCapIndex; }
    public List<float> DislikeCapIndex { get => dislikeCapIndex; }
    public bool AvaliationSave { get => avaliationSave; }
    public bool FirstAfterNewGame { get => firstAfterNewGame;}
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
    public List<float> likeCapIndex = new List<float>();
    [Header("Dislike")]
    private TextMeshProUGUI dislikesTxt;
    private float dislikePertick;
    public float dislikes;
    public float dislikesCap;
    [Header("DislikeIndex")]
    public List<TextMeshProUGUI> dislikesIndexList = new List<TextMeshProUGUI>();
    public List<float> dislikeCapIndex = new List<float>();
    [Header("OtherScripts")]
    private UpgradeManager upgradeManager;
    [SerializeField] private PostButton postButton;
    [SerializeField] private PostsMoneyScriptableObjects _config;

    private bool _isFirstLoaded = true;
    private bool _firstAfterNewGame = true;
    private void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameAvaliations);
        upgradeManager = GetComponent<UpgradeManager>();
        if (_config.newGameAvaliation)
        {
            File.Delete(Application.persistentDataPath + "/avaliation.json");
            _config.newGameAvaliation = false;
        }

    }
    public IEnumerator avaliationValuesAtualization()
    {
        yield return new WaitForSeconds(0.1f);       
        LoadGameAvaliations();
    }
    public void ResetAndStartAvaliation(float newLikeCap, float newDislikeCap)
    {
        if(_firstAfterNewGame)
        {
            dislikesCap += newDislikeCap;
            dislikes = 0;
            likesCap += newLikeCap;
            likes = 0;
        }
        else if (_isFirstLoaded && !_firstAfterNewGame)
        {
            dislikesCap += newDislikeCap + dislikeCapIndex[dislikeCapIndex.Count];
            dislikes = 0;
            likesCap += newLikeCap + likeCapIndex[likeCapIndex.Count];
            likes = 0;
        }
        else if (!_isFirstLoaded && !_firstAfterNewGame)
        {
            dislikesCap += newDislikeCap;
            dislikes = 0;
            likesCap += newLikeCap;
            likes = 0;
        }
        dislikeCapIndex.Add(dislikesCap);
        likeCapIndex.Add(likesCap);
        if (upgradeManager.AvaliationsOn == true)
        {
            likesTxt = likesIndexList[likesIndexList.Count - 1];
            dislikesTxt = dislikesIndexList[dislikesIndexList.Count - 1];
            UpdateUi();

            StartCoroutine(LikePerSecond());
            StartCoroutine(DislikePerSecond());
        }
        _isFirstLoaded = false;
        _firstAfterNewGame = false;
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
        AvaliationValues avaliationValues = new AvaliationValues(likeCapIndex, dislikeCapIndex, _config.newGameAvaliation, _firstAfterNewGame);
        string json = JsonUtility.ToJson(avaliationValues);
        string path = Application.persistentDataPath + "/avaliation.json";
        File.WriteAllText(path, json);
    }

    void LoadGameAvaliations()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/avaliation.json");
        AvaliationValues avaliationValues = JsonUtility.FromJson<AvaliationValues>(json);
        likeCapIndex = avaliationValues.LikeCapIndex;
        dislikeCapIndex = avaliationValues.DislikeCapIndex;
        _config.newGameAvaliation = avaliationValues.avaliationSave;
        _firstAfterNewGame = avaliationValues.firstAfterNewGame;
        for (int i = 0; i < likeCapIndex.Count; i++)
        {
            TextMeshProUGUI likeText = likesIndexList[i];
            float likeValueList = likeCapIndex[i];
            likeText.text = $"Likes: {likeValueList.ToString("F0")}";
        }
        for (int i = 0; i < dislikeCapIndex.Count; i++)
        {
            TextMeshProUGUI dislikeText = dislikesIndexList[i];
            float dislikeValueList = dislikeCapIndex[i];
            dislikeText.text = $"Dislikes: {dislikeValueList.ToString("F0")}";
        }
        StartCoroutine(OldLikesUis());
        StartCoroutine(OldDislikesUis());
    }
}