using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    [Header("Virus")]
    public float infectionLevel = 0f;
    public bool virusActive = false;

    [Header("Auto Infection")]
    public float infectionRate = 0.02f;

    bool virusSystemUnlocked = false;
    bool virusPaused = false;
    bool isGameOver = false;

    [Header("Referências")]
    public Empregado empregado;
    public MoneyManager moneyManager;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (!virusSystemUnlocked)
            return;

        IncreaseInfection(infectionRate * Time.deltaTime);
    }

    public void UnlockVirusSystem()
    {
        virusSystemUnlocked = true;
        Debug.Log("Sistema de vírus liberado");
    }

    public void IncreaseInfection(float amount)
    {
        if (isGameOver) return;

        infectionLevel += amount;
        infectionLevel = Mathf.Clamp01(infectionLevel);

        if (infectionLevel >= 1f)
        {
            TriggerGameOver();
            return;
        }

        if (infectionLevel >= 0.5f && !virusActive)
        {
            virusActive = true;

            if (VirusEventManager.Instance != null)
                VirusEventManager.Instance.StartVirus();
        }
    }

    public void CleanInfection(float amount)
    {
        infectionLevel -= amount;
        infectionLevel = Mathf.Clamp01(infectionLevel);
    }

    void TriggerGameOver()
    {
        isGameOver = true;
        virusActive = false;

        if (VirusEventManager.Instance != null)
            VirusEventManager.Instance.EndVirus();

        SceneManager.LoadScene("GameOver");
    }

    public void StopVirusTemporarily()
    {
        virusPaused = true;
        virusActive = false;

        if (VirusEventManager.Instance != null)
            VirusEventManager.Instance.EndVirus();
    }

    public void ResetVirus()
    {
        infectionLevel = 0f;
        virusActive = false;
        virusPaused = false;

        if (VirusEventManager.Instance != null)
            VirusEventManager.Instance.EndVirus();
    }
}
