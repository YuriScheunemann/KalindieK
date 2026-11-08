using System.IO;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Bought
{
    public bool abaComentsOn;
    public bool avaliationsOn;
    public bool newGameUpgrades;
    public Bought(bool AbaComentsOn, bool AvaliationsOn, bool newGameUpgrades)
    {
        abaComentsOn = AbaComentsOn;
        avaliationsOn = AvaliationsOn;
        this.newGameUpgrades = newGameUpgrades;
    }
    public bool AbaComentsOn { get => abaComentsOn; }
    public bool AvaliationsOn { get => avaliationsOn; }
    public bool NewGameUpgrades { get => newGameUpgrades; }
}
public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PostsMoneyScriptableObjects Configuration;
    public static UpgradeManager Instance;
    [SerializeField] private GameObject postsPrefab;

    [Header("Upgrade AbaComentários")]
    public float upgradeCostAbaComentarios;

    [Header("Upgrade Avaliation")]
    [SerializeField] private float upgradeCostAvaliation;

    [Header("Upgrade AbaPatrocínios")]
    [SerializeField] private UnityEvent onUpgradeAbaPatrocinios;
    [SerializeField] private float upgradeCostAbaPatrocinios;

    [Header("Booleanas")]
    public bool AbaComentsOn;
    //public bool AbaPatrociniosOn = false;
    public bool AvaliationsOn;

    [Header("Sounds")]
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;

    [Header("SaveEvents")]
    public UnityEvent OnSaveGame;
    public UnityEvent OnLoadGame;

    [Header("SpendMoneyBtns")]
    public bool isAlreadyCommentsSpended = false;
    public bool isAlreadyAvaliationsSpended = false;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        if (Configuration.newGameUpgrades)
        {
            AbaComentsOn = false;
            AvaliationsOn = false;
        }
        else
        {
           LoadGameUpgrades();
        }
        Configuration.newGameUpgrades = false;
    }
    public void UpgradeAbaComentarios(SpendMoneyButton spendBtn)
    {
        listener.PlayOneShot(clickSound);
        if (spendBtn.CanSpend(upgradeCostAbaComentarios))
        {
            spendBtn.ConfirmSpend(upgradeCostAbaComentarios);
            AbaComentsOn = true;
            SaveGameUpgrades();
            print("Upgrade de AbaComentários comprado com sucesso!");
        }
    }

    public void UpgradeAvaliation(SpendMoneyButton spendBtn)
    {
        listener.PlayOneShot(clickSound);
        if (spendBtn.CanSpend(upgradeCostAvaliation))
        {
            spendBtn.ConfirmSpend(upgradeCostAvaliation);
            AvaliationsOn = true;
            SaveGameUpgrades();
            print("Upgrade de Avaliação comprado com sucesso!");
        }
    }

    public void UpgradeAbaPatrocinios(SpendMoneyButton spendBtn)
    {
        listener.PlayOneShot(clickSound);
        if (spendBtn.CanSpend(upgradeCostAbaPatrocinios))
        {
            spendBtn.ConfirmSpend(upgradeCostAbaPatrocinios);
        }
    }

    private void SaveGameUpgrades()
    {
        Bought bought = new Bought(AbaComentsOn, AvaliationsOn, Configuration.newGameUpgrades);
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
        Configuration.newGameUpgrades = bought.NewGameUpgrades;
        print("Loaded upgrades: AbaComentsOn = " + AbaComentsOn + ", AvaliationsOn = " + AvaliationsOn);
    }
}