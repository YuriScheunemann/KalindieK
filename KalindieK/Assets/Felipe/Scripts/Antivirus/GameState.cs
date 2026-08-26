using UnityEngine;
using UnityEngine.SceneManagement;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    [Header("Virus")]
    [Range(0f, 1f)]
    public float infectionLevel = 0f;

    public bool virusActive = false;

    [Header("Auto Infection")]
    [SerializeField] private float infectionRate = 0.02f;

    [Header("Controle do Sistema")]
    private bool virusSystemUnlocked = false;
    private bool antivirusRunning = false;
    private bool virusDefeated = false;
    private bool isGameOver = false;
    private bool virusEventStarted = false;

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
        if (!virusSystemUnlocked)
            return;

        if (isGameOver)
            return;

        if (antivirusRunning)
            return;

        // =====================================================
        // SÓ AUMENTA SE UM NOVO EVENTO DE VÍRUS FOI LIBERADO
        // =====================================================

        if (!virusEventStarted)
            return;

        // =====================================================
        // INFECÇÃO GRADUAL
        // =====================================================

        IncreaseInfection(
            infectionRate * Time.deltaTime
        );
    }

    // =========================================================
    // LIBERAR SISTEMA
    // =========================================================

    public void UnlockVirusSystem()
    {
        virusSystemUnlocked = true;

        Debug.Log(
            "Sistema de vírus liberado."
        );
    }

    // =========================================================
    // NOVO EVENTO DE VÍRUS
    // =========================================================

    public void StartNewVirusEvent()
    {
        if (isGameOver)
            return;

        if (antivirusRunning)
            return;

        // =====================================================
        // COMEÇA NOVAMENTE DO ZERO
        // =====================================================

        infectionLevel = 0f;

        virusActive = false;

        virusDefeated = false;

        virusEventStarted = true;

        Debug.Log(
            "NOVO EVENTO DE VÍRUS INICIADO."
        );

        Debug.Log(
            "Infecção começou em 0."
        );

        // Garante que o visual esteja desligado
        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }
    }

    // =========================================================
    // AUMENTAR INFECÇÃO
    // =========================================================

    public void IncreaseInfection(float amount)
    {
        if (isGameOver)
            return;

        if (antivirusRunning)
            return;

        if (!virusEventStarted)
            return;

        infectionLevel += amount;

        infectionLevel = Mathf.Clamp01(
            infectionLevel
        );

        Debug.Log(
            "INFECCAO: " + infectionLevel
        );

        // =====================================================
        // GAME OVER
        // =====================================================

        if (infectionLevel >= 1f)
        {
            TriggerGameOver();
            return;
        }

        // =====================================================
        // ATIVA O VÍRUS AOS 50%
        // =====================================================

        if (
            infectionLevel >= 0.5f &&
            !virusActive &&
            !virusDefeated
        )
        {
            StartVirus();
        }
    }

    // =========================================================
    // ATIVAR VÍRUS
    // =========================================================

    void StartVirus()
    {
        virusActive = true;

        Debug.Log(
            "VIRUS ATIVADO!"
        );

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.StartVirus();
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

        infectionLevel = Mathf.Clamp01(
            infectionLevel
        );

        Debug.Log(
            "Infecção limpa: " +
            infectionLevel
        );
    }

    // =========================================================
    // COMEÇAR ANTIVÍRUS
    // =========================================================

    public void StartAntivirusTreatment()
    {
        if (!virusActive)
            return;

        antivirusRunning = true;

        virusActive = false;

        Debug.Log(
            "ANTIVÍRUS INICIADO."
        );

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }
    }

    // =========================================================
    // TERMINAR ANTIVÍRUS
    // =========================================================

    public void FinishAntivirusTreatment(bool success)
    {
        antivirusRunning = false;

        if (success)
        {
            // =================================================
            // ZERA COMPLETAMENTE
            // =================================================

            infectionLevel = 0f;

            virusActive = false;

            virusDefeated = true;

            // =================================================
            // PARA O EVENTO ATUAL
            // =================================================

            virusEventStarted = false;

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.EndVirus();
            }

            Debug.Log(
                "ANTIVÍRUS CONCLUÍDO!"
            );

            Debug.Log(
                "Infecção resetada para 0."
            );

            Debug.Log(
                "Nenhuma infecção acontecerá até um novo evento."
            );
        }
        else
        {
            // =================================================
            // FALHOU
            // =================================================

            virusActive = false;

            virusDefeated = false;

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.EndVirus();
            }

            Debug.Log(
                "ANTIVÍRUS FALHOU."
            );

            // Continua o evento
            virusEventStarted = true;
        }
    }

    // =========================================================
    // GAME OVER
    // =========================================================

    void TriggerGameOver()
    {
        isGameOver = true;

        virusActive = false;

        antivirusRunning = false;

        virusEventStarted = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }

        SceneManager.LoadScene(
            "GameOver"
        );
    }

    // =========================================================
    // RESET
    // =========================================================

    public void ResetVirus()
    {
        infectionLevel = 0f;

        virusActive = false;

        antivirusRunning = false;

        virusDefeated = false;

        virusEventStarted = false;

        isGameOver = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }
    }
}