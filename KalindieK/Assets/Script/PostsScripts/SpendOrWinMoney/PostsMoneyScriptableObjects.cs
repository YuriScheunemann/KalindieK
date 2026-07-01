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


    void OnEnable()
    {
        moneyAtualizated = 0f;
        maxMoneyWin = 0f;
        moneyInBank = 0f;
    }
}
