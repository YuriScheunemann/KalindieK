using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
public class SpendMoneyButton : MonoBehaviour
{
    public UnityEvent onButtonDown;
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    public float moneySpendPerButton;
    public bool isNoMoreMoneySpend = false;
    public static SpendMoneyButton Instance;
    public int[] howManyTimesPlayerCanPressButton;
    public int timesPlayerPressedButton;
    private void Awake()
    {
        Instance = this;
    }

    public void OnButtonDown()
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
