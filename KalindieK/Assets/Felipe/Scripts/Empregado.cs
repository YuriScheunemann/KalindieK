using UnityEngine;
using TMPro;
using System.Collections;

public class Empregado : MonoBehaviour
{
    private bool virusTriggered = false;

    [Header("Empregados")]
    public int totalEmployees = 0;
    public int busyEmployees = 0;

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
        if (!moneyManager.HasMoney(employeePrice))
        {
            ShowFeedback("Dinheiro insuficiente!");

            Debug.Log("Dinheiro insuficiente!");

            return;
        }

        // =====================================================
        // COMPRA DO EMPREGADO
        // =====================================================

        moneyManager.SpendMoney(employeePrice);

        totalEmployees++;

        employeePrice *= priceMultiplier;

        UpdateUI();

        ShowFeedback(
            "Você comprou um empregado!"
        );

        Debug.Log(
            "Comprou empregado!"
        );

        // =====================================================
        // PRIMEIRO EVENTO DO VÍRUS
        // =====================================================

        if (
            totalEmployees >= 5 &&
            !virusTriggered
        )
        {
            virusTriggered = true;

            Debug.Log(
                "EVENTO DO VÍRUS DISPARADO!"
            );

            if (GameState.Instance != null)
            {
                // Libera o sistema
                GameState.Instance.UnlockVirusSystem();

                // =================================================
                // COMEÇA O EVENTO COM INFECÇÃO = 0
                // =================================================

                GameState.Instance.StartNewVirusEvent();
            }
        }
    }

    void UpdateUI()
    {
        if (employeeText != null)
        {
            employeeText.text =
                $"Propagandas: {totalEmployees} ({busyEmployees} sites lançados)";
        }

        if (priceText != null)
        {
            priceText.text =
                $"Comprar: ${employeePrice:F0}";
        }
    }

    void ShowFeedback(string msg)
    {
        if (feedbackText != null)
        {
            StartCoroutine(
                FeedbackRoutine(msg)
            );
        }
    }

    IEnumerator FeedbackRoutine(string msg)
    {
        feedbackText.text = msg;

        yield return new WaitForSeconds(
            feedbackDuration
        );

        feedbackText.text = "";
    }
}