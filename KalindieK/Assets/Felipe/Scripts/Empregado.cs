using UnityEngine;
using TMPro;
using System.Collections;
using System.Xml.Schema;

public class Empregado : MonoBehaviour
{

    bool virusTrigged = false;
     [Header("Empregados")]
    public int totalEmployees = 0;
    public  int busyEmployees = 0;

    [Header("Preço")]
    public float employeePrice = 100;
    public float priceMultiplier = 1.2f;

    [Header("Referências")]
    public MoneyManager moneyManager;
    public TextMeshProUGUI employeeText;
    public TextMeshProUGUI priceText;

    [Header("Feedback")]
    public TextMeshProUGUI feedbackText;
    public float feedbackDuration = 2f;
        void Start()
    {
        UpdateUI();

        if (feedbackText != null)
            feedbackText.text = "";
    }

    public bool HasFreeEmployee()
    {
        return busyEmployees < totalEmployees;
    }

    public bool TryUseEmployee()
    {
        if (HasFreeEmployee())
        {
            busyEmployees++;
            UpdateUI();
            return true;
        }

        ShowFeedback("Sem empregados livres!");
        return false;
    }

    public void ReleaseEmployee()
    {
        busyEmployees--;

        if (busyEmployees < 0)
            busyEmployees = 0;

        UpdateUI();
    }

    public void BuyEmployee()
    {
        if (moneyManager.HasMoney(employeePrice))
        {
            moneyManager.SpendMoney(employeePrice);

            totalEmployees++;

            employeePrice *= priceMultiplier;

            UpdateUI();

            ShowFeedback("Você comprou um empregado! ");

            Debug.Log("Comprou empregado!");

            if (totalEmployees >= 5 && !virusTrigged)
        {
            virusTrigged = true;

            if(VirusEventManager.Instance != null)
               VirusEventManager.Instance.StartVirus();

            if(GameState.Instance != null)
                GameState.Instance.UnlockVirusSystem();
        }
        }
        else
        {
            ShowFeedback("Dinheiro insuficiente!");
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

    void ShowFeedback(string msg)
    {
        if (feedbackText != null)
            StartCoroutine(FeedbackRoutine(msg));
    }

    IEnumerator FeedbackRoutine(string msg)
    {
        feedbackText.text = msg;

        yield return new WaitForSeconds(feedbackDuration);

        feedbackText.text = "";
    }
}
