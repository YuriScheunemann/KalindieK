using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Bought
{
    public bool _abaComentsOn;
    public bool _avaliationsOn;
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
    [SerializeField] private float upgradeCostAvaliation;

    [Header("Upgrade AbaPatrocínios")]
    [SerializeField] private UnityEvent onUpgradeAbaPatrocinios;
    [SerializeField] private float upgradeCostAbaPatrocinios;

    [Header("Upgrade Blur")]
    internal int upgradeLevelBlur = 0;
    [SerializeField] private float upgradeCostBlur;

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


    void Awake()
    {
        Instance = this;      
    }
    void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveGameUpgrades);
        GameController.Instance.OnLoadGame.AddListener(LoadGameUpgrades);
        LoadGameUpgrades();
    }
    public void UpgradeAbaComentarios(SpendMoneyButton spendBtn)
    {
        listener.PlayOneShot(clickSound);
        if (spendBtn.CanSpend(upgradeCostAbaComentarios))
        {
            spendBtn.ConfirmSpend(upgradeCostAbaComentarios);
            AbaComentsOn = true;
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

    public void UpgradeBlur(SpendMoneyButton spendBtn)
    {
        listener.PlayOneShot(clickSound);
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
        print("Loaded upgrades: AbaComentsOn = " + AbaComentsOn + ", AvaliationsOn = " + AvaliationsOn);
    }  
}