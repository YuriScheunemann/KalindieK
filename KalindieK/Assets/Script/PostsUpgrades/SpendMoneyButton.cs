using System.Collections;
using System.IO;
using UnityEngine;

/*public class AlreadySpended
{
    public bool isAlreadyAvaliationsSpended;
    public bool isAlreadyCommentsSpended;
    public AlreadySpended(bool isAlreadyAvaliationsSpended, bool isAlreadyCommentsSpended)
    {
        this.isAlreadyAvaliationsSpended = isAlreadyAvaliationsSpended;
        this.isAlreadyCommentsSpended = isAlreadyCommentsSpended;       
    }
    public bool IsAlreadyAvaliationsSpended { get => isAlreadyAvaliationsSpended; }
    public bool IsAlreadyCommentsSpended { get => isAlreadyCommentsSpended; }    
}*/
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
    private bool _isAlreadyAvaliationsSpended = false;
    private bool _isAlreadyCommentsSpended = false;
    private void Start()
    {
        LoadSpendBtn();
       // GameController.Instance.OnSaveGame.AddListener(SaveSpendBtn);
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
                /*if (isAvaliationUpgradeButton)
                {
                    _isAlreadyAvaliationsSpended = true;
                    SaveSpendBtn();
                }
                else
                {
                    _isAlreadyCommentsSpended = true;
                    SaveSpendBtn();
                }*/
                gameObject.SetActive(false);
            }
        }
    }
  /*  public void SaveSpendBtn()
    {
        AlreadySpended alreadySpended = new AlreadySpended(_isAlreadyAvaliationsSpended, _isAlreadyCommentsSpended);
        string json = JsonUtility.ToJson(alreadySpended);
        string path = Application.persistentDataPath + "/spendBtns.json";
        File.WriteAllText(path, json);
    }*/
    private void LoadSpendBtn()
    {
       /* if (!File.Exists(Application.persistentDataPath + "/spendBtns.json"))
            return;
        string json = File.ReadAllText(Application.persistentDataPath + "/spendBtns.json");
        AlreadySpended alreadySpended = JsonUtility.FromJson<AlreadySpended>(json);  */     
        if (upgradeManager.AbaComentsOn)
            _isAlreadyCommentsSpended = true;  
        else
            _isAlreadyCommentsSpended = false;

        if (upgradeManager.AvaliationsOn)
            _isAlreadyAvaliationsSpended = true;
        else
            _isAlreadyAvaliationsSpended = false;
       
        if (_isAlreadyAvaliationsSpended && isAvaliationUpgradeButton)
        {
            gameObject.SetActive(false);
        }
        if (!isAvaliationUpgradeButton && _isAlreadyCommentsSpended)
        {
            gameObject.SetActive(false);
        }
    }
}