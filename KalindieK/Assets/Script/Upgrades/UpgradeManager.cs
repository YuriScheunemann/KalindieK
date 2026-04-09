using UnityEngine;
using UnityEngine.Events;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public static UpgradeManager Instance;
    [Header("Upgrade AbaComentários")]
    public UnityEvent onUpgradeAbaComentarios;
    public float upgradeCostAbaComentarios;

    [Header("Upgrade Avaliation")]
    public UnityEvent onUpgradeAvaliation;
    public float upgradeCostAvaliation;

    [Header("Upgrade AbaPatrocínios")]
    public UnityEvent onUpgradeAbaPatrocinios;
    public float upgradeCostAbaPatrocinios;

    [Header("Upgrade Blur")]
    internal int upgradeLevelBlur = 0;
    public float upgradeCostBlur;

    [Header("Booleanas")]
    public bool AbaComentariosOn = false;
    public bool AbaPatrociniosOn = false;
    public bool AvaliationOn = false;

    void Start()
    {
        Instance = this;
    }

    public void UpgradeAbaComentarios(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAbaComentarios)
            return;
        if (spendBtn.CanSpend())
        {            
            spendBtn.ConfirmSpend();
            onUpgradeAbaComentarios.Invoke();
            AbaComentariosOn = true;
        }
    }

    public void UpgradeAvaliation(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAvaliation)
            return;
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();
            onUpgradeAvaliation.Invoke();
            AvaliationOn = true;
        }
    }

    public void UpgradeAbaPatrocinios(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAbaPatrocinios)
            return;
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();
            onUpgradeAbaPatrocinios.Invoke();
            AbaPatrociniosOn = true;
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
