using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour, IMoney
{
    [Header("HUD")]
    public TMP_Text moneyValuetxt;     
    public float moneyPlayer { get; set; }    
    private PostsMoneyScriptableObjects Configuration;

    void Update()
    {
       
        if (PostButton.Instance != null && PostButton.Instance.clickTrue)
        {
            if (Configuration.moneyAtualizated < Configuration.maxMoneyWin)
            {                
                Configuration.moneyAtualizated += Time.deltaTime * Configuration.moneyWinPerSecond;
             
                Configuration.moneyAtualizated = Mathf.Min(Configuration.moneyAtualizated, Configuration.maxMoneyWin);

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
              
                UpdateUI();
            }
           
        }
    }

    void UpdateUI()
    {
        if (moneyValuetxt != null)
        {
            moneyValuetxt.text = Configuration.moneyAtualizated.ToString("F2") + "$";
        }
    }
}
