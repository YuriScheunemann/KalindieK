using System;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Events;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PostsMoneyScriptableObjects Configuration;
    [SerializeField] private Avaliations avaliations;
    [SerializeField] private Comments comments;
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

            //UpgradesOfPrefab.upgrades
            AbaComentsOn = true;
            /*GameObject commentsInstance = Instantiate(postsPrefab);

            // Procura o componente no prefab inteiro
            Comments comments = commentsInstance.GetComponentInChildren<Comments>(true);

            if (comments != null)
            {
                comments.gameObject.SetActive(true);

                AbaComentsOn = true;

                Debug.Log("Painel encontrado!");
            }*/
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
            /*GameObject postInstance = Instantiate(postsPrefab);
            Transform avaliations = postInstance.transform.Find("Avaliations");
            avaliations.gameObject.SetActive(true);
            AvaliationsOn = true;*/
        }
    }

    public void UpgradeAbaPatrocinios(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAbaPatrocinios)
            return;
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();
           /* onUpgradeAbaPatrocinios.Invoke();
            AbaPatrociniosOn = true;*/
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
