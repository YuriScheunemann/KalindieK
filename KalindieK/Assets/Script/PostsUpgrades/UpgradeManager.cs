using System.IO;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Bought
{
    private bool _abaComentsOn;
    private bool _avaliationsOn;
    public Bought(bool AbaComentsOn, bool AvaliationsOn)
    {
        _abaComentsOn = AbaComentsOn;
        _avaliationsOn = AvaliationsOn;
    }
    public bool AbaComentsOn { get => _abaComentsOn; }
    public bool AvaliationsOn { get => _avaliationsOn; }
}
public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PostsMoneyScriptableObjects Configuration;   
    public static UpgradeManager Instance;  
    [SerializeField] private GameObject postsPrefab;
    [Header("Upgrade AbaComentários")]   
    public float upgradeCostAbaComentarios;

    [Header("Upgrade Avaliation")]    
    public float upgradeCostAvaliation;

    [Header("Upgrade AbaPatrocínios")]
    public UnityEvent onUpgradeAbaPatrocinios;
    public float upgradeCostAbaPatrocinios;

    [Header("Upgrade Blur")]
    internal int upgradeLevelBlur = 0;
    public float upgradeCostBlur;

    [Header("Booleanas")]
    public bool AbaComentsOn = false;
    public bool AbaPatrociniosOn = false;
    public bool AvaliationsOn = false;
    public bool commentsOnGet;
    public bool avaliationsOnGet;

    [Header("SaveEvents")]
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
    }
    public void UpgradeAbaComentarios(SpendMoneyButton spendBtn)
    {
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();

            AbaComentsOn = true;
            commentsOnGet = AbaComentsOn;
        }
    }

    public void UpgradeAvaliation(SpendMoneyButton spendBtn)
    {       
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();            
            AvaliationsOn = true;
            avaliationsOnGet = AvaliationsOn;
            print("Upgrade de Avaliação comprado com sucesso!");
        }
    }

    public void UpgradeAbaPatrocinios(SpendMoneyButton spendBtn)
    {
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();          
        }
    }

    public void UpgradeBlur(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostBlur)
            return;
        Configuration.moneyAtualizated -= upgradeCostBlur;
        upgradeLevelBlur++;
        print($"Upgrade de Blur aumentado para o nível {upgradeLevelBlur}");
    }

    private void SaveGameUpgrades()
    {
        Bought bought = new Bought(AbaComentsOn, AvaliationsOn);
        string json = JsonUtility.ToJson(bought);
        string path = Application.persistentDataPath + "/upgrades.json";
        File.WriteAllText(path, json);
    }

    private void LoadGameUpgrades()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/upgrades.json");
        Bought bought = JsonUtility.FromJson<Bought>(json);
        AbaComentsOn = bought.AbaComentsOn;
        AvaliationsOn = bought.AvaliationsOn;
    }
}
