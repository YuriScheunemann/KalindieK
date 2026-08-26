using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "PostsMoneyScriptableObjects", menuName = "ScriptableObjects/PostsMoneyScriptableObjects", order = 1)]
public class PostsMoneyScriptableObjects : ScriptableObject
{    
    [Header("Money")]
    public float moneyWinPerSecond = 2f;
    public float moneyAtualizated;  
    public float maxMoneyWin = 100f;
    public float moneyInBank = 0f;
    public bool NewGame = true;
    private void OnEnable()
    {
        moneyAtualizated = 0f;
        moneyInBank = 0f;
        if (NewGame == true)
        {
            moneyAtualizated = 0f;
            moneyInBank = 0f;
            NewGame = false;
        }
    }
}
