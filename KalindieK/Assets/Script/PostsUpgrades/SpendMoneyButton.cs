using System.Collections;
using System.IO;
using UnityEngine;

public class AlreadySpended
{
    public bool isAlreadyAvaliationsSpended;
    public bool isAlreadyCommentsSpended;
    public bool newGameUpgrades;
    public AlreadySpended(bool isAlreadyAvaliationsSpended, bool isAlreadyCommentsSpended, bool newGameUpgrades)
    {
        this.isAlreadyAvaliationsSpended = isAlreadyAvaliationsSpended;
        this.isAlreadyCommentsSpended = isAlreadyCommentsSpended;
        this.newGameUpgrades = newGameUpgrades;
    }
    public bool IsAlreadyAvaliationsSpended { get => isAlreadyAvaliationsSpended; }
    public bool IsAlreadyCommentsSpended { get => isAlreadyCommentsSpended; }
    public bool NewGameUpgrades { get => newGameUpgrades; }
}
public class SpendMoneyButton : MonoBehaviour
{
    [Header("Instances")]
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    [SerializeField] private UpgradeManager upgradeManager;

    [Header("Values")]
    [SerializeField] private int timesPlayerPressedButton;
    [SerializeField] private int howManyTimesPlayerCanPressButton;

    [Header("Bools")]
    [SerializeField] private bool isAvaliationUpgradeButton;
    private bool isAlreadyAvaliationsSpended = false;
    private bool isAlreadyCommentsSpended = false;
    private void Start()
    {
        LoadSpendBtn();
        GameController.Instance.OnSaveGame.AddListener(SaveSpendBtn);
        if (isAvaliationUpgradeButton)
            Configuration.newGameUpgrades = false;
    }
    public bool CanSpend(float moneySpendPerButton)
    {
        if (Configuration.moneyAtualizated < moneySpendPerButton) return false;
        if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton) return false;
        return true;
    }

    public void ConfirmSpend(float moneySpendPerButton)
    {
        if (GameController.Instance != null)
        {
            GameController.Instance.SpendMoney(moneySpendPerButton);
            timesPlayerPressedButton += 1;
            if (timesPlayerPressedButton >= howManyTimesPlayerCanPressButton)
            {
                if (isAvaliationUpgradeButton)
                {
                    isAlreadyAvaliationsSpended = true;
                    SaveSpendBtn();
                }
                else
                {
                    isAlreadyCommentsSpended = true;
                    SaveSpendBtn();
                }
                gameObject.SetActive(false);
            }
        }
    }
    public void SaveSpendBtn()
    {
        AlreadySpended alreadySpended = new AlreadySpended(isAlreadyAvaliationsSpended, isAlreadyCommentsSpended, Configuration.newGameUpgrades);
        string json = JsonUtility.ToJson(alreadySpended);
        string path = Application.persistentDataPath + "/spendBtns.json";
        File.WriteAllText(path, json);
    }
    private void LoadSpendBtn()
    {
        if (!File.Exists(Application.persistentDataPath + "/spendBtns.json"))
            return;
        string json = File.ReadAllText(Application.persistentDataPath + "/spendBtns.json");
        AlreadySpended alreadySpended = JsonUtility.FromJson<AlreadySpended>(json);
        Configuration.newGameUpgrades = alreadySpended.newGameUpgrades;
        if (Configuration.newGameUpgrades)
        {
            isAlreadyAvaliationsSpended = false;
            isAlreadyCommentsSpended = false;
        }
        else
        {
            isAlreadyAvaliationsSpended = alreadySpended.isAlreadyAvaliationsSpended;
            isAlreadyCommentsSpended = alreadySpended.isAlreadyCommentsSpended;
        }
        if (isAlreadyAvaliationsSpended && isAvaliationUpgradeButton)
        {
            gameObject.SetActive(false);
        }
        if (!isAvaliationUpgradeButton && isAlreadyCommentsSpended)
        {
            gameObject.SetActive(false);
        }
    }
}