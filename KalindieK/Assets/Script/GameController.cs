using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Money
{
    public float _moneyAtualizated;
    public float _moneyInBank;
    public float _moneyWinPerButtonMax;
    public bool _newGame = true;
    public TMP_Text moneyValuetxt;
    public TMP_Text moneyShoptxt;
    public int postCount;
    public Money(float moneyAtualizated, float moneyInBank, float moneyWinPerButtonMax, bool newGame, TMP_Text moneyValuetxt, TMP_Text moneyShoptxt, int postCount)
    {
        _moneyAtualizated = moneyAtualizated;
        _moneyInBank = moneyInBank;
        _moneyWinPerButtonMax = moneyWinPerButtonMax;
        _newGame = newGame;
        this.moneyValuetxt = moneyValuetxt;
        this.moneyShoptxt = moneyShoptxt;
        this.postCount = postCount;
    }
    public float MoneyAtualizated { get => _moneyAtualizated; }
    public float MoneyInBank { get => _moneyInBank; }
    public float MoneyWinPerButtonMax { get => _moneyWinPerButtonMax; }
    public bool NewGame { get => _newGame; }
    public TMP_Text MoneyValueTxt { get => moneyValuetxt; }
    public TMP_Text MoneyShopTxt { get => moneyShoptxt; }
   
}

public class GameController : MonoBehaviour
{
    public static GameController Instance;
    [SerializeField] private PostAddictionInScroller postAddictionInScroller;

    [Header("  DAY SYSTEM  ")]

    [Range(1, 999)]
    public int day = 1;

    [Range(0, 23)]
    public int hour = 8;

    [Range(0, 59)]
    public int minute = 0;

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
    
    public int postCount = 0;
    void Awake()
    {
       Instance = this;        

        _likeAndDislike = GetComponent<LikeAndDislike>();
        _upgradeManager = GetComponent<UpgradeManager>();
    }

    private void Start()
    {
        UpdateUI();
        OnSaveGame.AddListener(SaveMoney);
        OnLoadGame.AddListener(LoadMoney);
    }
    public void StartUpdating(float moneyWinPerButton)
    {
        if (activeConfig == null) return;
        _moneyWinPerButtonMax += moneyWinPerButton;

        isUpdating = true;

        UpdateUI();
    }

    void Update()
    {
        if (!isUpdating || activeConfig == null)
            return;

        if (activeConfig.moneyAtualizated < _moneyWinPerButtonMax)
        {
            float velocityInThisFrame = _moneyWinPerButtonMax / 10f;
            activeConfig.moneyAtualizated += 1.25f * Time.deltaTime;
            UpdateUI();
        }
        else
        {
            isUpdating = false;
            postAddictionInScroller.AddPostInScroller();
            if (eventInvoked)
            {
                onMoneyMaxReached.Invoke();
                eventInvoked = false;
            }
        }
    }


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
        UpdateUI();
    }

    private void SaveMoney()
    {
        if (activeConfig == null)
            return;
        Money money = new Money(activeConfig.moneyAtualizated, activeConfig.moneyInBank, _moneyWinPerButtonMax, activeConfig.NewGame = false, moneyValuetxt, moneyShoptxt, postCount);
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
        activeConfig.NewGame = money.NewGame;
        moneyValuetxt = money.MoneyValueTxt;
        moneyShoptxt = money.MoneyShopTxt;
        postCount = money.postCount;
        postAddictionInScroller.LoadPostsInScroller();
        UpdateUI();
        print("Money loaded: " + money.MoneyAtualizated + "$");
    }
    public string GetDay()
    {
        return $"DIA {day}";
    }

    public string GetTime()
    {
        return $"{hour:00}:{minute:00}";
    }

    public string GetLocation()
    {
        return locationName;
    }

}
