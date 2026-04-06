using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "PostsMoneyScriptableObjects", menuName = "ScriptableObjects/PostsMoneyScriptableObjects", order = 1)]
public class PostsMoneyScriptableObjects : ScriptableObject
{    
    [Header("Money")]
    public float moneyWinPerSecond = 2f;
    public float moneyAtualizated;  


    void OnEnable()
    {
        moneyAtualizated = 0f;        
    }
}
