using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance;

    public float infectionLevel;
    public bool virusActive;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public void IncreaseInfection(float v)
    {
        infectionLevel = Mathf.Clamp01(infectionLevel + v);
        virusActive = infectionLevel > 0;
    }

    public void CleanInfection(float v)
    {
        infectionLevel = Mathf.Clamp01(infectionLevel - v);
        virusActive = infectionLevel > 0;
    }
}