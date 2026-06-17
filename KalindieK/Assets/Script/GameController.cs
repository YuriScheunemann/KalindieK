using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("HUD")]
    [SerializeField] private TMP_Text moneyValuetxt;
    [SerializeField] private TMP_Text moneyShoptxt;

    [Header("Config")]
    private PostsMoneyScriptableObjects activeConfig;

    [Header("Money Config")]
    public bool isUpdating = false;
    [SerializeField] private float moneyWinPerButton;
    [SerializeField] private float moneyWinPerButtonMax;
    private float lastMoneyAtualizated = 1;
    public float moneySpendPerButton;
    [SerializeField] private float maxMoneyWin;
    //[SerializeField] private float timeToMax = 10f;

    [Header("Events")]
    public UnityEvent onMoneyMaxReached;
    bool eventInvoked = true;

    [Header("Cronometro")]
    private float cronometro;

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

        //maxMoneyWin += moneyWinPerButton;

        isUpdating = true;               

        UpdateUI();
    }

    void Update()
    {
        if (!isUpdating || activeConfig == null)
            return;               

        if (activeConfig.moneyAtualizated < moneyWinPerButtonMax) //&& isUpdating)
        {
            float velocityInThisFrame = moneyWinPerButtonMax / 10f;
            // float previousValue = activeConfig.moneyAtualizated;
            // activeConfig.moneyAtualizated = activeConfig.moneyInBank;
            activeConfig.moneyAtualizated += 1.25f * Time.deltaTime ;           
            UpdateUI();
            //activeConfig.moneyAtualizated = Mathf.MoveTowards(activeConfig.moneyAtualizated, moneyWinPerButtonMax, velocityInThisFrame * Time.deltaTime);
            //activeConfig.moneyAtualizated += cronometro;
            /*if (activeConfig.moneyAtualizated <= moneyWinPerButtonMax)
            {
                //StartCoroutine(MoneyInBank());
                //cronometro = 0f;
            }*/

            // activeConfig.moneyAtualizated = 0;
            //float delta = activeConfig.moneyAtualizated - previousValue;
            //if(activeConfig.moneyAtualizated <= moneyWinPerButtonMax)
            // activeConfig.moneyInBank = Mathf.MoveTowards(lastMoneyAtualizated, moneyWinPerButtonMax, velocityInThisFrame * Time.deltaTime);//+= delta; 

           /* print("Money Atualizated: " + activeConfig.moneyAtualizated);
            print("Money In Bank: " + activeConfig.moneyInBank);*/
                      
        }       
        else
        {
            isUpdating = false;            
            //activeConfig.moneyAtualizated = 0;
            //timeToMax = 10f;            
            PostAddictionInScroller.Instance.AddPostInScroller();
            if (eventInvoked)
            {
                onMoneyMaxReached.Invoke();
                eventInvoked = false;
            }
        }
        //print(timeToMax);
    }

   /* IEnumerator MoneyInBank()
    { 
        while (isUpdating)
        {
            yield return new WaitForSeconds(1f);
            activeConfig.moneyInBank += 1.25f;
            print(activeConfig.moneyInBank);
           /* if (activeConfig.moneyInBank > maxMoneyWin)
                activeConfig.moneyInBank = maxMoneyWin;/
            UpdateUI();
            //yield return null;
        }
    }*/

    public void UpdateUI()
    {
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
            moneyShoptxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
           /* moneyValuetxt.text = cronometro.ToString("F2") + "$";
            moneyShoptxt.text = cronometro.ToString("F2") + "$";*/
        }
    }

    public void SpendMoney()
    {
        if(activeConfig.moneyAtualizated < moneySpendPerButton)
            return;
        activeConfig.moneyAtualizated -= moneySpendPerButton;
        moneyWinPerButtonMax -= moneySpendPerButton;
        UpdateUI();
    }
}

