using UnityEngine;
using UnityEngine.Events;
public class SpendMoneyButton : MonoBehaviour
{
    [Header("Instances")]    
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    [SerializeField] private UpgradeManager upgradeManager;
  
    [Header("Values")]
    public float moneySpendPerButton;       
    public int timesPlayerPressedButton;
    public int howManyTimesPlayerCanPressButton;    
    public int BtnIndex;
    public bool isNoMoreMoneySpend = false;

    public bool CanSpend()
    {
        DeterminarCusto();

        if (Configuration.moneyAtualizated < moneySpendPerButton) return false;
        if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton) return false;
        return true;
    }

    private void DeterminarCusto()
    {
        if (BtnIndex == 1) moneySpendPerButton = upgradeManager.upgradeCostAbaComentarios;
        else if (BtnIndex == 2) moneySpendPerButton = upgradeManager.upgradeCostAvaliation;
        else if (BtnIndex == 3) moneySpendPerButton = upgradeManager.upgradeCostAbaPatrocinios;
    }

    public void ConfirmSpend()
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.moneySpendPerButton = moneySpendPerButton;
            GameController.Instance.SpendMoney();
            timesPlayerPressedButton += 1;
            print("Times player pressed button: " + timesPlayerPressedButton);
            if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton)
                gameObject.SetActive(false);            
        }
    }
}

