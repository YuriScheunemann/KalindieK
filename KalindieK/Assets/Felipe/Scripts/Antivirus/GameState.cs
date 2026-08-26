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

    [Header("Controle")]
    private bool virusSystemUnlocked = false;
    private bool antivirusRunning = false;
    private bool virusDefeated = false;
    private bool virusEventStarted = false;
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
        if (!virusSystemUnlocked)
            return;

        if (isGameOver)
            return;

        if (antivirusRunning)
            return;

        if (!virusEventStarted)
            return;

        // =====================================================
        // A INFECÇÃO COMEÇA EM 0 E SOBE GRADUALMENTE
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

        // Começa exatamente em ZERO
        infectionLevel = 0f;

        virusActive = false;
        virusDefeated = false;

        // Libera o evento
        virusEventStarted = true;

        Debug.Log(
            "NOVO EVENTO DE VÍRUS!"
        );

        Debug.Log(
            "Infecção começou em 0."
        );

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

        // =====================================================
        // AUMENTA
        // =====================================================

        infectionLevel += amount;

        infectionLevel = Mathf.Clamp01(
            infectionLevel
        );

        Debug.Log(
            "INFECCAO: " +
            infectionLevel
        );

        // =====================================================
        // ASSIM QUE PASSAR DE ZERO → VÍRUS ATIVO
        // =====================================================

        if (
            infectionLevel > 0f &&
            !virusActive &&
            !virusDefeated
        )
        {
            StartVirus();
        }

        // =====================================================
        // GAME OVER
        // =====================================================

        if (infectionLevel >= 1f)
        {
            TriggerGameOver();

            return;
        }
    }

    // =========================================================
    // ATIVAR VÍRUS
    // =========================================================

    void StartVirus()
    {
        virusActive = true;

        Debug.Log(
            "⚠ VIRUS ATIVADO!"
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
        {
            Debug.Log(
                "ANTIVÍRUS: nenhum vírus ativo."
            );

            return;
        }

        antivirusRunning = true;

        // Desliga visualmente o vírus
        virusActive = false;

        if (VirusEventManager.Instance != null)
        {
            VirusEventManager.Instance.EndVirus();
        }

        Debug.Log(
            "ANTIVÍRUS INICIADO!"
        );
    }

    // =========================================================
    // FINALIZAR ANTIVÍRUS
    // =========================================================

    public void FinishAntivirusTreatment(bool success)
    {
        antivirusRunning = false;

        // =====================================================
        // ACERTO
        // =====================================================

        if (success)
        {
            // ZERA TUDO
            infectionLevel = 0f;

            virusActive = false;

            virusDefeated = true;

            // Para completamente o evento atual
            virusEventStarted = false;

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.EndVirus();
            }

            Debug.Log(
                "✅ ANTIVÍRUS CONCLUÍDO!"
            );

            Debug.Log(
                "Infecção resetada para 0."
            );

            Debug.Log(
                "Aguardando novo evento..."
            );
        }

        // =====================================================
        // ERRO
        // =====================================================

        else
        {
            virusActive = true;

            virusDefeated = false;

            // Continua o evento
            virusEventStarted = true;

            if (VirusEventManager.Instance != null)
            {
                VirusEventManager.Instance.StartVirus();
            }

            Debug.Log(
                "❌ ANTIVÍRUS FALHOU!"
            );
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