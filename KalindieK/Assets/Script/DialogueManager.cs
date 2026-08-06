using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public GameObject[] TeleportTrigger;

    public GameObject[] portas;
    [Header("UI")]
    public GameObject painel;
    public TextMeshProUGUI textoDialogo;

    [Header("Typewriter")]
    public float velocidadeTexto = 0.03f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip somLetra;

    private string[] falas;
    private int index;

    private bool escrevendo;

    private TriggerDialogo npcAtual;

    public void IniciarDialogo(string[] novasFalas, TriggerDialogo npc)
    {
        falas = novasFalas;
        npcAtual = npc;

        index = 0;

        painel.SetActive(true);

        MostrarFala();
    }

    void Update()
    {
        if (painel.activeSelf && Input.GetMouseButtonDown(0))
        {
            if (escrevendo)
            {
                StopAllCoroutines();

                textoDialogo.text = falas[index];

                escrevendo = false;
            }
            else
            {
                ProximaFala();
            }
        }
    }

    void MostrarFala()
    {
        StopAllCoroutines();
        StartCoroutine(TypeWriter());
    }

    IEnumerator TypeWriter()
    {
        escrevendo = true;

        textoDialogo.text = "";

        int contador = 0;

        foreach (char letra in falas[index])
        {
            textoDialogo.text += letra;

            if (char.IsLetterOrDigit(letra))
            {
                contador++;

                if (contador == 1 || contador % 3 == 0)
                {
                    if (somLetra != null)
                        audioSource.PlayOneShot(somLetra);
                }
            }

            yield return new WaitForSeconds(velocidadeTexto);
        }

        escrevendo = false;
    }
    void ProximaFala()
    {
        index++;

        if (index >= falas.Length)
        {
            FecharDialogo();
            return;
        }

        MostrarFala();
    }

    void FecharDialogo()
    {
        StopAllCoroutines();

        audioSource.Stop();

        escrevendo = false;

        painel.SetActive(false);

        if (npcAtual != null)
        {
            npcAtual.FinalizarDialogo();

            foreach (GameObject porta in portas)
                porta.SetActive(false);

            foreach (GameObject trigger in TeleportTrigger)
                trigger.SetActive(true);
        }
    }
}