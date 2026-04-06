using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Empregado : MonoBehaviour
{
    [Header("Empregados")]
    public int totalEmployees = 0;
    public int busyEmployees = 0;

    [Header("Preço")]
    public float employeePrice = 100;
    public float priceMultiplier = 1.2f; // preço sobe

    [Header("Referências")]
    public MoneyManager moneyManager;
    public TextMeshProUGUI employeeText;
    public TextMeshProUGUI priceText;

    void Start()
    {
        UpdateUI();
    }

    public bool HasFreeEmployee()
    {
        return busyEmployees < totalEmployees;
    }

    public void UseEmployee()
    {
        busyEmployees++;
        UpdateUI();
    }

    public void ReleaseEmployee()
    {
        busyEmployees--;
        if (busyEmployees < 0) busyEmployees = 0;
        UpdateUI();
    }

    public void BuyEmployee()
    {
        if (moneyManager.HasMoney(employeePrice))
        {
            moneyManager.SpendMoney(employeePrice);

            totalEmployees++;

            // aumenta preço (tycoon padrão)
            employeePrice *= priceMultiplier;

            UpdateUI();

            Debug.Log("Comprou empregado!");
        }
        else
        {
            Debug.Log("Dinheiro insuficiente!");
        }
    }

    void UpdateUI()
    {
        if (employeeText != null)
            employeeText.text = $"Empregados: {totalEmployees} ({busyEmployees} ocupados)";

        if (priceText != null)
            priceText.text = $"Comprar: ${employeePrice:F0}";
    }
}
