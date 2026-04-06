using UnityEngine;
using TMPro;   
using System.Collections;   

public class MoneyButton : MonoBehaviour
{
    public MoneyManager moneyManager;
    public float workTime = 2f;
    public float reward = 20f;

    public TextMeshProUGUI feedbackText;
    private bool isWorking = false;

    public void Work()
    {
        Debug.Log(("CLICO"));
        if (!isWorking)
            StartCoroutine(WorkRoutine());
    }

    IEnumerator WorkRoutine()
    {
        isWorking = true;

        feedbackText.text = "Trabalhando...";

        yield return new WaitForSeconds(workTime);

        moneyManager.AddMoney(reward);

        feedbackText.text = "+$" + reward;

        isWorking = false;
    }
}
