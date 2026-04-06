using UnityEngine;
using TMPro;

public class ShopSystem : MonoBehaviour
{
    [Header("Money")]
    public PostsMoneyScriptableObjects moneySO;

    [Header("UI")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI employeeText;
    public TextMeshProUGUI costText;

    [Header("Employee")]
    public int employees = 0;
    public float employeeCost = 50f;
    public float costMultiplier = 1.5f;

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        moneyText.text = "Money: $" + moneySO.moneyAtualizated.ToString("F0");
        employeeText.text = "Employees: " + employees;
        costText.text = "Cost: $" + employeeCost.ToString("F0");
    }

    public void BuyEmployee()
    {
        if (moneySO.moneyAtualizated >= employeeCost)
        {
            moneySO.moneyAtualizated -= employeeCost;

            employees++;

            moneySO.moneyWinPerSecond += 1f;

            employeeCost *= costMultiplier;

            UpdateUI();
        }
        else
        {
            Debug.Log("Sem dinheiro!");
        }
    }
}
