using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Money
{
    public float _moneyAtualizated;
    public float _moneyInBank;
    public float _moneyWinPerButtonMax;
    public bool _newGame = true;
    public int postCount;
    public bool alreadyPublished;
    public Money(float moneyAtualizated, float moneyInBank, float moneyWinPerButtonMax, bool newGame, int postCount, bool isAddedToList)
    {
        _moneyAtualizated = moneyAtualizated;
        _moneyInBank = moneyInBank;
        _moneyWinPerButtonMax = moneyWinPerButtonMax;
        _newGame = newGame;
        this.postCount = postCount;
        this.alreadyPublished = isAddedToList;
    }
    public float MoneyAtualizated { get => _moneyAtualizated; }
    public float MoneyInBank { get => _moneyInBank; }
    public float MoneyWinPerButtonMax { get => _moneyWinPerButtonMax; }
    public bool NewGame { get => _newGame; }
    public int PostCount { get => postCount; }
    public bool IsAddedToList { get => alreadyPublished; }
}

public class GameController : MonoBehaviour
{
    public static GameController Instance;
    [SerializeField] private PostAddictionInScroller postAddictionInScroller;

    /*[Header("  DAY SYSTEM  ")]

   /* [Range(1, 999)]
    public int day = 1;

    [Range(0, 23)]
    public int hour = 8;

    [Range(0, 59)]
    public int minute = 0;*/

    public string locationName = "Escritório";

    [Header("HUD")]
    [SerializeField] private TMP_Text moneyValuetxt;
    [SerializeField] private TMP_Text moneyShoptxt;

    [Header("Config")]
    [SerializeField] private PostsMoneyScriptableObjects activeConfig;

    [Header("Money Config")]
    public bool isUpdating = false;
    [SerializeField] private float _moneyWinPerButtonMax;

    [Header("Events")]
    public UnityEvent onMoneyMaxReached;
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;

    [Header("Booleans")]
    bool eventInvoked = true;

    [Header("Scripts")]
    private LikeAndDislike _likeAndDislike;
    private UpgradeManager _upgradeManager;

    [Header("GetComponents")]
    public LikeAndDislike LikeAndDislike { get => _likeAndDislike; }
    public UpgradeManager UpgradeManager { get => _upgradeManager; }
    private bool alreadyPublished = false;
    public int postCount = 0;

    void Awake()
    {
        Instance = this;
        _likeAndDislike = GetComponent<LikeAndDislike>();
        _upgradeManager = GetComponent<UpgradeManager>();
    }

    private void Start()
    {
        if (activeConfig.newGame)
        {
            File.Delete(Application.persistentDataPath + "/money.json");
            activeConfig.newGame = false;
            activeConfig.moneyAtualizated = 0f;
            activeConfig.moneyInBank = 0f;
            _moneyWinPerButtonMax = 0f;
            postCount = 0;
            SaveMoney();
        }
        else
        {
            if (File.Exists(Application.persistentDataPath + "/money.json"))
            {
                LoadMoney();
                // OnLoadGame.AddListener(LoadMoney);              
            }
            else
            {
                SaveMoney();
                // OnSaveGame.AddListener(SaveMoney);              
            }
        }
        UpdateUI();
    }
    public void StartUpdating(float moneyWinPerButton)
    {
        if (activeConfig == null) return;
        if (alreadyPublished)
        {            
            moneyWinPerButton = 0f;
            alreadyPublished = false;
        }            
        _moneyWinPerButtonMax += moneyWinPerButton;
        isUpdating = true;
        SaveMoney();
        UpdateUI();
    }

    void Update()
    {
        /*if (_canSave)
            StartCoroutine(SaveCoroutine());*/
        if (!isUpdating || activeConfig == null)
            return;

        if (activeConfig.moneyAtualizated < _moneyWinPerButtonMax)
        {
            float velocityInThisFrame = _moneyWinPerButtonMax / 10f;
            activeConfig.moneyAtualizated += 1.25f * Time.deltaTime;
            UpdateUI();
        }
        else if (activeConfig.moneyAtualizated >= _moneyWinPerButtonMax)
        {
            isUpdating = false;
            postAddictionInScroller.AddPostInScroller();
            alreadyPublished = true;
            activeConfig.moneyAtualizated = _moneyWinPerButtonMax;
           /* if (eventInvoked)
            {
                onMoneyMaxReached.Invoke();
                eventInvoked = false;
            }*/
            SaveMoney();
        }
    }
    /* private IEnumerator SaveCoroutine()
     {
         bool canSaveIE = false;
         _canSave = canSaveIE;
         yield return new WaitForSeconds(3);
         SaveMoney();
         canSaveIE = true;
         _canSave = canSaveIE;
     }*/
    public void UpdateUI()
    {
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
            moneyShoptxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
        }
    }

    public void SpendMoney(float moneySpendPerButton)
    {
        if (activeConfig.moneyAtualizated < moneySpendPerButton)
            return;
        activeConfig.moneyAtualizated -= moneySpendPerButton;
        _moneyWinPerButtonMax -= moneySpendPerButton;
        SaveMoney();
        UpdateUI();
    }
    public void NumberOfPosts(int morePost)
    {
        postCount += morePost;
        SaveMoney();
    }

    private void SaveMoney()
    {
        Money money = new Money(activeConfig.moneyAtualizated, activeConfig.moneyInBank, _moneyWinPerButtonMax, activeConfig.newGame, postCount, alreadyPublished);
        string json = JsonUtility.ToJson(money);
        string path = Application.persistentDataPath + "/money.json";
        File.WriteAllText(path, json);
    }

    private void LoadMoney()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/money.json");
        Money money = JsonUtility.FromJson<Money>(json);
        activeConfig.moneyAtualizated = money.MoneyAtualizated;
        activeConfig.moneyInBank = money.MoneyInBank;
        _moneyWinPerButtonMax = money.MoneyWinPerButtonMax;
        activeConfig.newGame = money.NewGame;
        postCount = money.postCount;
        alreadyPublished = money.IsAddedToList;
        UpdateUI();
    }
    /*public string GetDay()
    {
        return $"DIA {day}";
    }

    public string GetTime()
    {
        return $"{hour:00}:{minute:00}";
    }*/

    public string GetLocation()
    {
        return locationName;
    }

}