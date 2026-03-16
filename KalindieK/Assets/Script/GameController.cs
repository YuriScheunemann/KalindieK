using TMPro;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    [Header("HUD")]
    public TMP_Text moneyValuetxt;

    private PostsMoneyScriptableObjects activeConfig;
    private bool isUpdating = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    // Chamado pelo botão quando clicado
    public void StartUpdating(PostsMoneyScriptableObjects config)
    {
        if (config == null) return;

        activeConfig = config;
        isUpdating = true;
        UpdateUI();
    }

    void Update()
    {
        // Usamos uma flag bool (isUpdating) para evitar depender da instância do botão
        if (isUpdating && activeConfig != null)
        {
            if (activeConfig.moneyAtualizated < activeConfig.maxMoneyWin)
            {
                activeConfig.moneyAtualizated += Time.deltaTime * activeConfig.moneyWinPerSecond;
                activeConfig.moneyAtualizated = Mathf.Min(activeConfig.moneyAtualizated, activeConfig.maxMoneyWin);
                UpdateUI();
            }
        }
    }

    void UpdateUI()
    {
        // O check 'moneyValuetxt != null' evita o NullReference se a UI sumir
        if (moneyValuetxt != null && activeConfig != null)
        {
            moneyValuetxt.text = activeConfig.moneyAtualizated.ToString("F2") + "$";
        }
    }
}

