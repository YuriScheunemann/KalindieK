using UnityEngine;
using System;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    [Header("Estado do Vírus")]
    public bool virusActive;

    // =========================================================
    // EVENTOS
    // =========================================================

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
    // COMEÇAR VÍRUS
    // =========================================================

    public void StartVirus()
    {
        virusActive = true;

        Debug.Log("Virus INICIADO");

        OnVirusStart?.Invoke();
    }

    // =========================================================
    // FINALIZAR VÍRUS
    // =========================================================

    public void EndVirus()
    {
        virusActive = false;

        Debug.Log("Virus FINALIZADO");

        OnVirusEnd?.Invoke();
    }
}