using UnityEngine;
using UnityEngine.SceneManagement;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    [Header("Virus")]
    public float infectionLevel = 0f;
    public bool virusActive = false;

    [Header("Auto Infection")]
    public float infectionRate = 0.02f;

    private bool virusSystemUnlocked = false;
    private bool virusPaused = false;
    private bool isGameOver = false;

    [Header("Referências")]
    public Empregado empregado;
    public MoneyManager moneyManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Sistema ainda não foi liberado
        if (!virusSystemUnlocked)
            return;

        // Se estiver pausado, não aumenta
        if (virusPaused)
            return;

        // Aumenta a infecção automaticamente
        IncreaseInfection(infectionRate * Time.deltaTime);
    }

    // =========================================================
    // LIBERAR SISTEMA DE VÍRUS
    // =========================================================

    public void UnlockVirusSystem()
    {
        virusSystemUnlocked = true;

        Debug.Log("Sistema de vírus liberado");
    }

    // =========================================================
    // AUMENTAR INFECÇÃO
    // =========================================================

    public void IncreaseInfection(float amount)
    {
        if (isGameOver)
            return;

        if (virusPaused)
            return;

        infectionLevel += amount;

        infectionLevel = Mathf.Clamp01(infectionLevel);

        // =====================================================
        // GAME OVER
        // =====================================================

        if (infectionLevel >= 1f)
        {
            TriggerGameOver();
            return;
        }

        // =====================================================
        // ATIVAR VÍRUS
        // =====================================================

        if (infectionLevel >= 0.5f && !virusActive)
        {
            virusActive = true;

            Debug.Log("GameState: vírus ativado");

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.StartVirus();
            }
        }
    }

    // =========================================================
    // LIMPAR INFECÇÃO
    // =========================================================

    public void CleanInfection(float amount)
    {
        if (isGameOver)
            return;

        infectionLevel -= amount;

        infectionLevel = Mathf.Clamp01(infectionLevel);

        // Se limpar abaixo de 50%, desativa o vírus
        if (infectionLevel < 0.5f && virusActive)
        {
            virusActive = false;

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.EndVirus();
            }
        }
    }

    // =========================================================
    // GAME OVER
    // =========================================================

    void TriggerGameOver()
    {
        isGameOver = true;

        virusActive = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }

        SceneManager.LoadScene("GameOver");
    }

    // =========================================================
    // PAUSAR VÍRUS
    // =========================================================

    public void StopVirusTemporarily()
    {
        virusPaused = true;

        virusActive = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }
    }

    // =========================================================
    // RESETAR VÍRUS
    // =========================================================

    public void ResetVirus()
    {
        infectionLevel = 0f;

        virusActive = false;

        virusPaused = false;

        isGameOver = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }
    }
}