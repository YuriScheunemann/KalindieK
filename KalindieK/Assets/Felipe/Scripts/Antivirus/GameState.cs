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

    // 💾 SAVE
    [System.Serializable]
    public class SaveData
    {
        public float infectionLevel;
        public int totalEmployees;
        public int busyEmployees;
        public float money;
    }

    SaveData lastSave;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (!virusSystemUnlocked || virusPaused || isGameOver) return;

        IncreaseInfection(infectionRate * Time.deltaTime);
    }

    public void UnlockVirusSystem()
    {
        virusSystemUnlocked = true;
        Debug.Log("Sistema de vírus ativado");
    }

    // 📈 INFECÇÃO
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

    // 💀 GAME OVER
    void TriggerGameOver()
    {
        isGameOver = true;
        virusActive = false;

        SceneManager.LoadScene("GameOver");
    }
    // 💾 SAVE
    public void SaveCheckpoint()
    {
        lastSave = new SaveData();

        lastSave.infectionLevel = infectionLevel;
        lastSave.totalEmployees = empregado.totalEmployees;
        lastSave.busyEmployees = empregado.busyEmployees;
        lastSave.money = moneyManager.moneyData.moneyAtualizated;

        Debug.Log("SAVE COMPLETO");
    }

    // 🔄 LOAD
    public void LoadCheckpoint()
    {
        if (lastSave == null)
        {
            Debug.LogWarning("Sem save");
            return;
        }

        infectionLevel = lastSave.infectionLevel;

        empregado.totalEmployees = lastSave.totalEmployees;
        empregado.busyEmployees = lastSave.busyEmployees;

        moneyManager.moneyData.moneyAtualizated = lastSave.money;

        empregado.UpdateUI();

        virusActive = false;
        isGameOver = false;
        virusPaused = false;

        Debug.Log("LOAD COMPLETO");
    }

    public void StopVirusTemporarily()
    {
        virusPaused = true;
        virusActive = false;
    }

    // ▶️
    public void ResumeVirus(float delay)
    {
        StartCoroutine(ResumeRoutine(delay));
    }

    IEnumerator ResumeRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        virusPaused = false;
    }

    public void ResetVirus()
    {
        infectionLevel = 0f;
        virusActive = false;
        virusPaused = false;
    }
}
