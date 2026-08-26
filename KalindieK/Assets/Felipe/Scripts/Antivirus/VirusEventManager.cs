using UnityEngine;
using System;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    [Header("Estado do Vírus")]
    public bool virusActive;

    [Header("Som do Virus")]
    [SerializeField] private AudioSource virusSound;
    [SerializeField] private AudioClip virusClip;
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
        if(virusActive)
            return;

        virusActive = true;

        Debug.Log("Virus INICIADO");

        //Toca o som
        if(virusSound != null && virusClip != null)
        {
            virusSound.clip = virusClip;
            virusSound.loop = true;
            virusSound.Play();
        }

        OnVirusStart?.Invoke();
    }

    // =========================================================
    // FINALIZAR VÍRUS
    // =========================================================

    public void EndVirus()
    {
        virusActive = false;

        Debug.Log("Virus FINALIZADO");

        if(virusSound != null)
        {
            virusSound.Stop();
        }

        OnVirusEnd?.Invoke();
    }
}