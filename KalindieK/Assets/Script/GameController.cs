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
    public static GameController Instance;    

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

    public void ButtonID(int typeIndex)
    {       
        if (typeIndex < PostButton.Instance.buttonsIndex.Length)
        {
            int currentID = PostButton.Instance.buttonsIndex[typeIndex];

            if (currentID == 0)
            {
                maxMoneyWin = 100.0f;
                moneyWinPerSecond = 2f;
                moneyAtualizated = 0f;
                UpdateUI();
            }
            if (currentID == 1)
            {
                maxMoneyWin = 200.0f;
                moneyWinPerSecond = 4f;
                moneyAtualizated = 0f;
                UpdateUI();
            }
            if (currentID == 2)
            {
                    maxMoneyWin = 300.0f;
                    moneyWinPerSecond = 6f;
                    moneyAtualizated = 0f;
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
