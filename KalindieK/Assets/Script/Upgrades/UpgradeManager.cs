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

    void Start()
    {
        Instance = this;
    }

    public void UpgradeAbaComentarios()
    {
        SpendMoneyButton.Instance.OnSpend();
        if (Configuration.moneyAtualizated < upgradeCostAbaComentarios)
            return;        
        onUpgradeAbaComentarios.Invoke();
    }

    public void UpgradeAvaliation()
    {
        if (Configuration.moneyAtualizated < upgradeCostAvaliation)
            return;
       Configuration.moneyAtualizated -= upgradeCostAvaliation;
       onUpgradeAvaliation.Invoke();
    }

    public void UpgradeAbaPatrocinios()
    {
        if (Configuration.moneyAtualizated < upgradeCostAbaPatrocinios)
            return;
        Configuration.moneyAtualizated -= upgradeCostAbaPatrocinios;
        onUpgradeAbaPatrocinios.Invoke();
    }

    public void UpgradeBlur()
    {
        if (Configuration.moneyAtualizated < upgradeCostBlur)
            return;
        Configuration.moneyAtualizated -= upgradeCostBlur;
        upgradeLevelBlur++;
        print($"Upgrade de Blur aumentado para o nível {upgradeLevelBlur}");
    }
}
