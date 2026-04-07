using TMPro;
using UnityEngine;
using UnityEngine.Events;
public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("HUD")]
    [SerializeField] private TMP_Text moneyValuetxt;

    [Header("Config")]
    private PostsMoneyScriptableObjects activeConfig;

    [Header("Money Config")]
    private bool isUpdating = false;
    private bool MaxMoneyCapNew = false;    
    public int moneyWinPerButton;
    public int moneyWinPerButtonMax;
    public float moneySpendPerButton;
    public float maxMoneyWin;

    [Header("Views")]
    public bool isButtonPressed = false;
    public bool viewsStopUpdated = false;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    { 
        UpdateUI();
    }
    public void StartUpdating(PostsMoneyScriptableObjects config)
    {
        if (config == null) return;
        print($"Configuração recebida para atualização: {moneyWinPerButton}");       
        activeConfig = config;
        maxMoneyWin += moneyWinPerButton;
        isUpdating = true;
        UpdateUI();
    }

    void Update()
    {        
        if (isUpdating && activeConfig != null)
        {
            if (MaxMoneyCapNew)
            {
                moneyWinPerButtonMax += moneyWinPerButton;
                MaxMoneyCapNew = false;
               
            }
            if (activeConfig.moneyAtualizated < moneyWinPerButtonMax)
            {
                activeConfig.moneyAtualizated += Time.deltaTime * activeConfig.moneyWinPerSecond;
                activeConfig.moneyAtualizated = Mathf.Min(activeConfig.moneyAtualizated, maxMoneyWin);
                UpdateUI();
            }
            else if (activeConfig.moneyAtualizated >= moneyWinPerButtonMax) 
            {
                isUpdating = false;  
                MaxMoneyCapNew = true;
                isButtonPressed = false;
                viewsStopUpdated = true;
                print($"Configuração de dinheiro por botão aumentada para: {maxMoneyWin}");
            }

        }
    }
   
    public void UpdateUI()
    {
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
            isButtonPressed = true;
        }
    }

    public void SpendMoney()
    {
        if(activeConfig.moneyAtualizated < moneySpendPerButton)
            return;
        activeConfig.moneyAtualizated -= moneySpendPerButton;
        moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";        
    }
}

