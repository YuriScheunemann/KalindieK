using UnityEngine;
using System;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    public bool virusActive;

    public Action OnVirusStart;
    public Action OnVirusEnd;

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

    // =========================================================
    // INICIAR VÍRUS
    // =========================================================

    public void StartVirus()
    {
        virusActive = true;

        Debug.Log("================================");
        Debug.Log("VIRUS INICIADO");
        Debug.Log("CHAMANDO OnVirusStart");
        Debug.Log("================================");

        OnVirusStart?.Invoke();
    }

    // =========================================================
    // FINALIZAR VÍRUS
    // =========================================================

    public void EndVirus()
    {
        virusActive = false;

        Debug.Log("VIRUS FINALIZADO");

        OnVirusEnd?.Invoke();
    }
}