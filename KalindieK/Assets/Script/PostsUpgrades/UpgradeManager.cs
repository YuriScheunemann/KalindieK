using UnityEngine;
using UnityEngine.Events;

public class Bought
{
    private bool _AbaComentsOn;
    public Bought(bool AbaComentsOn)
    {
        _AbaComentsOn = AbaComentsOn;
    }
    public bool AbaComentsOn { get => _AbaComentsOn; }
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

    void Awake()
    {
        Instance = this;
    }

    public void UpgradeAbaComentarios(SpendMoneyButton spendBtn)
    {
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();

            AbaComentsOn = true;            
        }
    }

    public void UpgradeAvaliation(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAvaliation)
            return;
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();            
            AvaliationsOn = true;         
        }
    }

    public void UpgradeAbaPatrocinios(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAbaPatrocinios)
            return;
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
}
