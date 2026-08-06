using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Money
{
    private float _moneyAtualizated;
    private float _moneyInBank;
    private float _moneyWinPerButtonMax;
    public Money(float moneyAtualizated, float moneyInBank, float moneyWinPerButtonMax)
    {
        _moneyAtualizated = moneyAtualizated;
        _moneyInBank = moneyInBank;
        _moneyWinPerButtonMax = moneyWinPerButtonMax;
    }
    public float MoneyAtualizated { get => _moneyAtualizated; }
    public float MoneyInBank { get => _moneyInBank; }
    public float MoneyWinPerButtonMax { get => _moneyWinPerButtonMax; }
}
public class GameController : MonoBehaviour
{
    public static GameController Instance;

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
    private PostsMoneyScriptableObjects activeConfig;

    [Header("Money Config")]
    public bool isUpdating = false;

    [SerializeField] private float _moneyWinPerButtonMax;
    public float moneySpendPerButton;

    [Header("Events")]
    public UnityEvent onMoneyMaxReached;
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;  

    [Header("Booleans")]
    bool eventInvoked = true;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
        OnSaveGame.AddListener(SaveMoney);
        OnLoadGame.AddListener(LoadMoney);
    }
    public void StartUpdating(PostsMoneyScriptableObjects config, float moneyWinPerButton)
    {
        if (config == null) return;

        activeConfig = config;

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
            PostAddictionInScroller.Instance.AddPostInScroller();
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

    public void SpendMoney()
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
        Money money = new Money(activeConfig.moneyAtualizated, activeConfig.moneyInBank, _moneyWinPerButtonMax);
        string json = JsonUtility.ToJson(money);
        string path = Application.persistentDataPath + "/money.json";
        File.WriteAllText(path, json);
    }

    private void LoadMoney()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/money.json");
        Money money = JsonUtility.FromJson<Money>(json);
        if (activeConfig != null)
        {
            activeConfig.moneyAtualizated = money.MoneyAtualizated;
            activeConfig.moneyInBank = money.MoneyInBank;
            _moneyWinPerButtonMax = money.MoneyWinPerButtonMax;
        }
        UpdateUI();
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
    /* private bool _newGame = true;
    public Money(float moneyAtualizated, float moneyInBank, float moneyWinPerButtonMax, bool newGame)
    {
        _moneyAtualizated = moneyAtualizated;
        _moneyInBank = moneyInBank;
        _moneyWinPerButtonMax = moneyWinPerButtonMax;
        _newGame = newGame;
    }
    public float MoneyAtualizated { get => _moneyAtualizated; }
    public float MoneyInBank { get => _moneyInBank; }
    public float MoneyWinPerButtonMax { get => _moneyWinPerButtonMax; }
    public bool NewGame { get => _newGame; }
}
public class GameController : MonoBehaviour
{


@@ -115,7 +118,7 @@ public class GameController : MonoBehaviour
    {
        if (activeConfig == null)
            return;
        Money money = new Money(activeConfig.moneyAtualizated, activeConfig.moneyInBank, _moneyWinPerButtonMax);
        Money money = new Money(activeConfig.moneyAtualizated, activeConfig.moneyInBank, _moneyWinPerButtonMax, activeConfig.NewGame);
    */
}
