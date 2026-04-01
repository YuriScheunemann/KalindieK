using UnityEngine;
using UnityEngine.Events;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] public PostsMoneyScriptableObjects Configuration;

    [Header("Upgrade AbaComentários")]
    public UnityEvent onUpgradeAbaComentarios;
    public float upgradeCostAbaComentarios = 200f;

    [Header("Upgrade Avaliation")]
    public UnityEvent onUpgradeAvaliation;
    public float upgradeCostAvaliation = 100f;

    [Header("Upgrade AbaPatrocínios")]
    public UnityEvent onUpgradeAbaPatrocinios;
    public float upgradeCostAbaPatrocinios = 150f;

    [Header("Upgrade Blur")]
    internal int upgradeLevelBlur = 0;
    public float upgradeCostBlur = 60f;

    void Start()
    {
        
    }

    public void UpgradeAbaComentarios()
    {
        if(Configuration.moneyAtualizated < upgradeCostAbaComentarios)
            return;
        Configuration.moneyAtualizated -= upgradeCostAbaComentarios;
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
