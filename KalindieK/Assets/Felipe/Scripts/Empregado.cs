using UnityEngine;
using TMPro;
using System.Collections;
using System.IO;

[System.Serializable]
public class Advertising
{
    public int totalEmployees;
    public int busyEmployees;
    public float employeePrice;
    public bool _newGame = true;
    public Advertising(int totalEmployees, int busyEmployees, float employeePrice, bool newGame)
    {
        this.totalEmployees = totalEmployees;
        this.busyEmployees = busyEmployees;
        this.employeePrice = employeePrice;
        _newGame = newGame;
    }
    public int TotalEmployees { get => totalEmployees; }
    public int BusyEmployees { get => busyEmployees; }
    public float EmployeePrice { get => employeePrice; }
    public bool NewGame { get => _newGame; }
}
public class Empregado : MonoBehaviour
{
    private bool virusTriggered = false;

    [Header("Empregados")]
    public int totalEmployees = 0;
    public int busyEmployees = 0;

    [Header("Preço")]
    public float employeePrice = 100;
    public float priceMultiplier = 1.2f;

    [Header("Referências")]
    public MoneyManager moneyManager;
    public TextMeshProUGUI employeeText;
    public TextMeshProUGUI priceText;

    [Header("Feedback")]
    public TextMeshProUGUI feedbackText;
    public float feedbackDuration = 2f;

    [SerializeField] private PostsMoneyScriptableObjects _config;
    [SerializeField] private MissaoNotificacao _missionNotification;
    private bool _canSave = true;
    [SerializeField] private GameObject btnBuy;
    void Start()
    {
        if (!_config.newAdvertising)
            LoadAdvertising();
        else
        {
            File.Delete(Application.persistentDataPath + "/advertising.json");
        }
        UpdateUI();

        if (feedbackText != null)
            feedbackText.text = "";
    }
    public void AdvertisingCanLoad()
    {
        _config.newAdvertising = false;
    }
    /* private void Update()
     {
         if (_canSave)
             StartCoroutine(SaveIE());
     }*/
    public bool HasFreeEmployee()
    {
        return busyEmployees < totalEmployees;
    }

    public bool TryUseEmployee()
    {
        if (HasFreeEmployee())
        {
            busyEmployees++;

            UpdateUI();

            return true;
        }

        ShowFeedback("Sem empregados livres!");

        return false;
    }
    public void CanReleaseAdvertising()
    {
        if (busyEmployees >= totalEmployees)
            _missionNotification.NoAdvertising();           
        else        
            _missionNotification.MissaoRoutine();    

    }
    public void ReleaseEmployee()
    {
        if (busyEmployees < 0)
            busyEmployees = 0;

        if (busyEmployees < totalEmployees)
        {
            busyEmployees++;
            SaveAdvertising();
        }

        else if (busyEmployees > totalEmployees)
            busyEmployees = totalEmployees;

        UpdateUI();
    }

    public void BuyEmployee()
    {
        if (_config.moneyAtualizated < employeePrice)
        {
            ShowFeedback("Dinheiro insuficiente!");

            //Debug.Log("Dinheiro insuficiente!");

            return;
        }

        // =====================================================
        // COMPRA DO EMPREGADO
        // =====================================================

        // moneyManager.SpendMoney(employeePrice);
        GameController.Instance.SpendMoney(employeePrice);

        totalEmployees++;
        employeePrice *= priceMultiplier;
        btnBuy.SetActive(false);
        UpdateUI();
        SaveAdvertising();
        ShowFeedback(
            "Você comprou um empregado!"
        );



        // =====================================================
        // PRIMEIRO EVENTO DO VÍRUS
        // =====================================================

        if (
            totalEmployees >= 5 &&
            !virusTriggered
        )
        {
            virusTriggered = true;

            if (GameState.Instance != null)
            {
                // Libera o sistema
                GameState.Instance.UnlockVirusSystem();

                // =================================================
                // COMEÇA O EVENTO COM INFECÇÃO = 0
                // =================================================

                GameState.Instance.StartNewVirusEvent();
            }
        }
    }
    void UpdateUI()
    {
        if (employeeText != null)
        {
            employeeText.text =
                $"Propagandas: {totalEmployees} ({busyEmployees} propagandas lançados)";
        }

        if (priceText != null)
        {
            priceText.text =
                $"Comprar: ${employeePrice:F0}";
        }
    }

    void ShowFeedback(string msg)
    {
        if (feedbackText != null)
        {
            StartCoroutine(
                FeedbackRoutine(msg)
            );
        }
    }

    IEnumerator FeedbackRoutine(string msg)
    {
        feedbackText.text = msg;

        yield return new WaitForSeconds(
            feedbackDuration
        );

        feedbackText.text = "";
    }
    /* IEnumerator SaveIE()
     {
         bool _canSaveIE = false;
         _canSave = _canSaveIE;
         SaveAdvertising();
         yield return new WaitForSeconds(10f);
         _canSaveIE = true;
         _canSave = _canSaveIE;
     }*/
    void SaveAdvertising()
    {
        Advertising advertising = new Advertising(totalEmployees, busyEmployees, employeePrice, _config.newAdvertising);
        string json = JsonUtility.ToJson(advertising);
        string path = Application.persistentDataPath + "/advertising.json";
        File.WriteAllText(path, json);
    }
    void LoadAdvertising()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/advertising.json");
        Advertising advertising = JsonUtility.FromJson<Advertising>(json);
        totalEmployees = advertising.totalEmployees;
        busyEmployees = advertising.busyEmployees;
        employeePrice = advertising.employeePrice;
        _config.newAdvertising = advertising._newGame;
        UpdateUI();
    }
}