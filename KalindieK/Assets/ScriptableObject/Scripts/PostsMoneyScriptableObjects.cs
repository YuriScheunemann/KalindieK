using UnityEngine;

[CreateAssetMenu(fileName = "PostsMoneyScriptableObjects", menuName = "ScriptableObjects/PostsMoneyScriptableObjects", order = 1)]
public class PostsMoneyScriptableObjects : ScriptableObject
{
    [Header("Money")]
    public float moneyWinPerSecond = 2f;
    public float moneyAtualizated;
    public float maxMoneyWin = 100f;
    public float moneyInBank = 0f;
    public bool newGame = true;
    public bool newGameViews = true;
    public bool newGameUpgrades = true;
    public bool newGameImages = true;
    public bool newGameAvaliation = true;
    public bool newGameComments = true;
    public bool newGameLoadPost = true;
    public bool newGameQuest = true;
    public bool newAdvertising = true;
    public bool newGameCutscene = true;
    public bool newGameEmail = true;
    /* private void OnEnable()
     {
         if (newGame == true)
         {
             moneyAtualizated = 0f;
             moneyInBank = 0f;
             newGame = false;
            Debug.Log("NEWGAMEFALSE");
         }
     }*/

    public void NewGameBtn()
    {
        newGame = true;
        newGameViews = true;
        newGameUpgrades = true;
        newGameImages = true;
        newGameAvaliation = true;
        newGameComments = true;
        newGameLoadPost = true;
        newGameQuest = true;
        newAdvertising = true;
        newGameCutscene = true;
        newGameEmail = true;
    }
}
