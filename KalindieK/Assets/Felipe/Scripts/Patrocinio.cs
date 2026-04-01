using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
public class Patrocinio : MonoBehaviour
{
    public Empregado employeeSystem;
    public MoneyManager moneyManager;

    public Button sponsorButton;
    public TextMeshProUGUI feedbackText;

    [Header("Cooldown")]
    public float cooldown = 60f;
    private bool isOnCooldown = false;

    [Header("Trabalho")]
    public float workDuration = 10f;

    [Header("Chance + Pity")]
    public float baseChance = 0.2f;
    public float pityIncrease = 0.05f;
    private int currentPity = 0;

    void Start()
    {
        sponsorButton.onClick.AddListener(StartSponsorship);
    }

    void StartSponsorship()
    {
        if (isOnCooldown)
        {
            feedbackText.text = "Em cooldown!";
            return;
        }

        if (!employeeSystem.HasFreeEmployee())
        {
            feedbackText.text = "Sem empregados livres!";
            return;
        }

        employeeSystem.UseEmployee();
        StartCoroutine(DoSponsorship());
    }

    IEnumerator DoSponsorship()
    {
        feedbackText.text = "Trabalhando...";
        sponsorButton.interactable = false;
        isOnCooldown = true;

        yield return new WaitForSeconds(workDuration);

        float finalChance = baseChance + (currentPity * pityIncrease);
        finalChance = Mathf.Clamp01(finalChance);

        if (Random.value <= finalChance)
        {
            float reward = Random.Range(100f, 300f);

            moneyManager.AddMoney(reward);

            feedbackText.text = "Ganhou $" + reward;
            currentPity = 0;
        }
        else
        {
            feedbackText.text = "Falhou...";
            currentPity++;
        }

        employeeSystem.ReleaseEmployee();

        yield return new WaitForSeconds(cooldown);

        isOnCooldown = false;
        sponsorButton.interactable = true;
        feedbackText.text = "Pronto!";
    }
}
