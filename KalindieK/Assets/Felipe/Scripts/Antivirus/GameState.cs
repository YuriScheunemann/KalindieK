using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    [Header("Virus")]
    public float infectionLevel = 0f;
    public bool virusActive = false;

    [Header("Auto Infection")]
    public float infectionRate = 0.02f;

    bool virusSystemUnlocked = false;  

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!virusSystemUnlocked) return; 

        IncreaseInfection(infectionRate * Time.deltaTime);
    }

    public void UnlockVirusSystem()
    {
        virusSystemUnlocked = true;
        Debug.Log("Sistema de vírus ATIVADO");
    }

    public void IncreaseInfection(float amount)
    {
        infectionLevel += amount;
        infectionLevel = Mathf.Clamp01(infectionLevel);

        if (infectionLevel >= 0.5f && !virusActive)
        {
            virusActive = true;

            Debug.Log("VIRUS DISPARADO");

            if (VirusEventManager.Instance != null)
                VirusEventManager.Instance.StartVirus();
        }
    }

    public void CleanInfection(float amount)
    {
        infectionLevel -= amount;
        infectionLevel = Mathf.Clamp01(infectionLevel);

        if (infectionLevel <= 0)
        {
            virusActive = false;
        }
    }
}
