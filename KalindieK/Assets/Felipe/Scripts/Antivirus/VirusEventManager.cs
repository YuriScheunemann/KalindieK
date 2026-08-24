using UnityEngine;
using System;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    public bool virusActive;

    // EVENTOS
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

    public void StartVirus()
    {
        virusActive = true;

        Debug.Log("Virus INICIADO");

        OnVirusStart?.Invoke();
    }

    public void EndVirus()
    {
        virusActive = false;

        Debug.Log("Virus FINALIZADO");

        OnVirusEnd?.Invoke();
    }
}
