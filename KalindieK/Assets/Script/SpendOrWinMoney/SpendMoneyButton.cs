using UnityEngine;
using UnityEngine.Events;
public class SpendMoneyButton : MonoBehaviour
{
    [Header("Instances")]
    public static SpendMoneyButton Instance;
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public UpgradeManager upgradeManager;

    [Header("Event")]
    public UnityEvent onButtonDown;

    [Header("Values")]
    public float moneySpendPerButton;       
    public int timesPlayerPressedButton;
    public bool isNoMoreMoneySpend = false;

    [Header("Indexs")]
    public int[] howManyTimesPlayerCanPressButton;
    public int[] BtnIndex;
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (BtnIndex[0] == 1) 
        { 
            moneySpendPerButton = upgradeManager.upgradeCostAbaComentarios;
            onButtonDown = upgradeManager.onUpgradeAbaComentarios;
        }
        else if (BtnIndex[0] == 2)
        {
            moneySpendPerButton = upgradeManager.upgradeCostAvaliation;
            onButtonDown = upgradeManager.onUpgradeAvaliation;
        }
        else if (BtnIndex[0] == 3)
        {
            moneySpendPerButton = upgradeManager.upgradeCostAbaPatrocinios;
            onButtonDown = upgradeManager.onUpgradeAbaPatrocinios;
        }
    }
    public void OnSpend()
    {

        if (Configuration.moneyAtualizated < moneySpendPerButton)
            return;
        if(timesPlayerPressedButton >= howManyTimesPlayerCanPressButton.Length)
        {
            gameObject.SetActive(false);           
        }
        if (GameController.Instance != null)
        {            
            GameController.Instance.moneySpendPerButton = moneySpendPerButton;            
            GameController.Instance.SpendMoney();
            timesPlayerPressedButton += 1;
        }           
    }
}
