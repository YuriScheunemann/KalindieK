using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RewardSysten : MonoBehaviour
{
    [Header("Referencias de UI")]
    public GameObject rewardPanel;
    public TextMeshProUGUI rewardText;
    public Button acceptButton;

    [Header("Tempo")]
    public float timeBetweenRewards = 30f;

    [Header("Sistema de Chance")]
    public float baseChance = 0.1f; // 10%
    public float pityIncrease = 0.05f; // +5% por falha
    public int maxPity = 10; // limite

    [Header("Recompensa")]
    public int minMoney = 50;
    public int maxMoney = 150;

    private int currentPity = 0;
    private bool isWaiting;

    void Start()
    {
        rewardPanel.SetActive(false);
        acceptButton.onClick.AddListener(ClaimReward);
        StartCoroutine(RewardTimerRoutine());
    }

    IEnumerator RewardTimerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(timeBetweenRewards);
            ShowRewardPanel();
        }
    }

    void ShowRewardPanel()
    {
        rewardText.text = "Tente ganhar dinheiro!";
        rewardPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ClaimReward()
    {
        float finalChance = baseChance + (currentPity * pityIncrease);
        finalChance = Mathf.Clamp01(finalChance); // limita a 100%

        float roll = Random.value;

        Debug.Log($"Chance: {finalChance} | Roll: {roll}");

        if (roll <= finalChance)
        {
            int money = Random.Range(minMoney, maxMoney + 1);
            Debug.Log("GANHOU: $" + money);

            rewardText.text = "Você ganhou $" + money;

            currentPity = 0; // reseta pity
        }
        else
        {
            currentPity++;
            currentPity = Mathf.Min(currentPity, maxPity);

            rewardText.text = "Nada dessa vez...";
            Debug.Log("Perdeu. Pity atual: " + currentPity);
        }
    }
}
