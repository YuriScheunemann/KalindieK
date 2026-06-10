using UnityEngine;
using UnityEngine.Events;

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
            Transform[] children = postsPrefab.GetComponentsInChildren<Transform>(true);

            foreach (Transform child in children)
            {
                GameObject commentsInstance = Instantiate(postsPrefab);
                Transform avaliations = commentsInstance.transform.Find("Avaliations");
                avaliations.gameObject.SetActive(true);
                AbaComentariosOn = true;
            }
        }
    }

    public void UpgradeAvaliation(SpendMoneyButton spendBtn)
    {
        if (Configuration.moneyAtualizated < upgradeCostAvaliation)
            return;
        if (spendBtn.CanSpend())
        {
            spendBtn.ConfirmSpend();
            GameObject postInstance = Instantiate(postsPrefab);
            Transform avaliations = postInstance.transform.Find("Avaliations");
            avaliations.gameObject.SetActive(true);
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
