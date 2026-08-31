using UnityEngine;

public class SpendMoneyButton : MonoBehaviour
{
    [Header("Instances")]    
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    [SerializeField] private UpgradeManager upgradeManager;
  
    [Header("Values")]
    [SerializeField] private int timesPlayerPressedButton;
    [SerializeField] private int howManyTimesPlayerCanPressButton;    
  
    public bool isNoMoreMoneySpend = false;
  
    public bool CanSpend(float moneySpendPerButton)
    {
        if (Configuration.moneyAtualizated < moneySpendPerButton) return false;
        if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton) return false;
        return true;
    }  

    public void ConfirmSpend(float moneySpendPerButton)
    {       
        if (GameController.Instance != null)
        {
            GameController.Instance.SpendMoney(moneySpendPerButton);
            timesPlayerPressedButton += 1;          
            if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton)
                gameObject.SetActive(false);            
        }
    }
}

