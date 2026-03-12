using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour, IMoney
{
    [Header("HUD")]
    public TMP_Text moneyValuetxt;
    public float moneyAtualizated;
    [Header("Money")]
    public float moneyWinPerSecond = 2f;   
    public float moneyPlayer { get; set; }
    [Header("MaxMoneyWin")]
    public float maxMoneyWin = 100.0f;    
   
    void Update()
    {
        if (PostButton.Instance != null && PostButton.Instance.clickTrue)
        {
            if (moneyAtualizated < maxMoneyWin)
            {                
                moneyAtualizated += Time.deltaTime * moneyWinPerSecond;
             
                moneyAtualizated = Mathf.Min(moneyAtualizated, maxMoneyWin);

                UpdateUI();
            }
        }
    }

    void UpdateUI()
    {
        if (moneyValuetxt != null)
        {
            moneyValuetxt.text = moneyAtualizated.ToString("F2") + "$";
        }
    }
}
