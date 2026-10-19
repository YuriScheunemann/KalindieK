using System.IO;
using UnityEngine;

public class AlreadySpended
{
    public bool isAlreadySpended;
    public AlreadySpended(bool isAlreadySpended)
    {
        this.isAlreadySpended = isAlreadySpended;
    }
    public bool IsAlreadySpendedMethod { get => isAlreadySpended; }

}
public class SpendMoneyButton : MonoBehaviour
{
    [Header("Instances")]
    [SerializeField] public PostsMoneyScriptableObjects Configuration;
    [SerializeField] private UpgradeManager upgradeManager;

    [Header("Values")]
    [SerializeField] private int timesPlayerPressedButton;
    [SerializeField] private int howManyTimesPlayerCanPressButton;

    public bool isNoMoreMoneySpend = false;
    private bool isAlreadySpended = false;
    private void Start()
    {
        GameController.Instance.OnSaveGame.AddListener(SaveSpendBtn);
        LoadSpendBtn();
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
                gameObject.SetActive(false);
                isAlreadySpended = true;
            }
        }
    }
    public void SaveSpendBtn()
    {
        AlreadySpended alreadySpended = new AlreadySpended(isAlreadySpended);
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
        isAlreadySpended = alreadySpended.IsAlreadySpendedMethod;
        if (isAlreadySpended)
        {
            gameObject.SetActive(false);
        }
    }
}