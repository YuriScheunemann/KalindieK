using TMPro;
using UnityEngine;
using UnityEngine.Events;
public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("HUD")]
    [SerializeField] private TMP_Text moneyValuetxt;
    [SerializeField] private TMP_Text moneyShoptxt;

    [Header("Config")]
    private PostsMoneyScriptableObjects activeConfig;

    [Header("Money Config")]
    private bool isUpdating = false;
    public bool MaxMoneyMaxNew = false;    
    public float moneyWinPerButton;
    public float moneyWinPerButtonMax;  
    public float moneySpendPerButton;
    public float maxMoneyWin;    

    [Header("Events")]
    public UnityEvent onMoneyMaxReached;
    bool eventInvoked = true;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    { 
        UpdateUI();
    }
    public void StartUpdating(PostsMoneyScriptableObjects config, float moneyWinPerButton)
    {
        if (config == null) return;

        activeConfig = config;

        moneyWinPerButtonMax += moneyWinPerButton;

        maxMoneyWin += moneyWinPerButton;

        isUpdating = true;               

        UpdateUI();
    }

    void Update()
    {
        if (!isUpdating || activeConfig == null) return;

        float timeToMax = 10f;

        if (activeConfig.moneyAtualizated < moneyWinPerButtonMax)
        {
            // Calcula quanta grana ainda falta para chegar ao máximo
            float faultMoney = moneyWinPerButtonMax - activeConfig.moneyAtualizated;

            // A velocidade por segundo necessária para cobrir essa distância em X segundos
            // Nota: Se você quer que mude em 10 segundos a partir do ZERO, o cálculo seria: moneyWinPerButtonMax / 10f
            float velocityInThisFrame = faultMoney / timeToMax;
            // Move o valor atual em direção ao máximo de forma suave e controlada pelo deltaTime
            activeConfig.moneyAtualizated = Mathf.MoveTowards(activeConfig.moneyAtualizated,moneyWinPerButtonMax, velocityInThisFrame * Time.deltaTime);

            UpdateUI();
        }
        /* if (activeConfig.moneyAtualizated < moneyWinPerButtonMax)
         {            
             float frameGain = Time.deltaTime * activeConfig.moneyWinPerSecond;

             activeConfig.moneyAtualizated += frameGain;

             activeConfig.moneyAtualizated = Mathf.Min(activeConfig.moneyAtualizated, maxMoneyWin);
             UpdateUI();
         }*/
        else
        {
            isUpdating = false;

            PostAddictionInScroller.Instance.AddPostInScroller();
            if (eventInvoked)
            {
                onMoneyMaxReached.Invoke();
                eventInvoked = false;
            }
        }
    }
   
    public void UpdateUI()
    {
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
            moneyShoptxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
        }
    }

    public void SpendMoney()
    {
        if(activeConfig.moneyAtualizated < moneySpendPerButton)
            return;
        activeConfig.moneyAtualizated -= moneySpendPerButton;       
        UpdateUI();
    }
}

