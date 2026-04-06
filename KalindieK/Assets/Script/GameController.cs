using TMPro;
using UnityEngine;
using UnityEngine.Events;
public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("HUD")]
    [SerializeField]
    private TMP_Text moneyValuetxt;

    private PostsMoneyScriptableObjects activeConfig;
    private bool isUpdating = false;
    private bool MaxMoneyCapNew = false;
    public int moneyWinPerButton;
    public int moneyWinPerButtonMax;
    public float moneySpendPerButton;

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
        config.maxMoneyWin += moneyWinPerButton;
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
                activeConfig.moneyAtualizated = Mathf.Min(activeConfig.moneyAtualizated, activeConfig.maxMoneyWin);
                UpdateUI();
            }
            else if (activeConfig.moneyAtualizated >= moneyWinPerButtonMax) 
            {
                isUpdating = false;  
                MaxMoneyCapNew = true;
                print($"Configuração de dinheiro por botão aumentada para: {activeConfig.maxMoneyWin}");
            }

        }
    }
   
    public void UpdateUI()
    {
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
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

