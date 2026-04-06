using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public PostsMoneyScriptableObjects moneyData;

    public void AddMoney(float amount)
    {
        moneyData.moneyAtualizated += amount;

        // trava no máximo
        //if (moneyData.moneyAtualizated > moneyData.maxMoneyWin)
          //  moneyData.moneyAtualizated = moneyData.maxMoneyWin;

        Debug.Log("Money: " + moneyData.moneyAtualizated);
    }

    public bool HasMoney(float amount)
    {
        return moneyData.moneyAtualizated >= amount;
    }

    public void SpendMoney(float amount)
    {
        moneyData.moneyAtualizated -= amount;

        if (moneyData.moneyAtualizated < 0)
            moneyData.moneyAtualizated = 0;
    }
}
