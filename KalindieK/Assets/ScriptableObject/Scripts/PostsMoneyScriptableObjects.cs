using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "PostsMoneyScriptableObjects", menuName = "ScriptableObjects/PostsMoneyScriptableObjects", order = 1)]
public class PostsMoneyScriptableObjects : ScriptableObject
{
    [Header("Money")]
    public float moneyWinPerSecond = 2f;
    public float moneyAtualizated;
    public float maxMoneyWin = 100f;
    [Header("NewGame")]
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
    public bool newGamePatron = true;  
    public bool newGameMiniGameVirus = true;
    [Header("GameOver")]
    public bool haveGameOver = false;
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
        newGamePatron = true;
        newGameMiniGameVirus = true;
        haveGameOver = false;
        File.Delete(Application.persistentDataPath + "/patron.json");
        File.Delete(Application.persistentDataPath + "/quest.json");
        File.Delete(Application.persistentDataPath + "/upgrades.json");
        File.Delete(Application.persistentDataPath + "/virusminigame.json");
    }
}
