using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogueFinal : MonoBehaviour
{
    [System.Serializable]
    public class Fala
    {
        public string personagem;

        [TextArea(3, 8)]
        public string texto;
    }

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI nomeTexto;
    [SerializeField] private TextMeshProUGUI dialogoTexto;

    [Header("Falas")]
    [SerializeField] private List<Fala> falas = new List<Fala>();

    [Header("Typewriter")]
    [SerializeField] private float velocidade = 0.04f;

    [Header("Som")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip somLetra;
    [SerializeField] private float intervaloSom = 0.03f;

    [Header("Próxima Cena")]
    [SerializeField] private string cenaDepoisDoDialogo;

    private Coroutine coroutine;

    private int falaAtual;

    private bool escrevendo;

    private string textoAtual;

    private void Start()
    {
        if (DialogueProgress.Instance == null)
        {
            Debug.LogError("DialogueProgress não encontrado na cena.");
            return;
        }

        falaAtual = 0;

        if (falas.Count > 0)
        {
            MostrarFala();
        }
        else
        {
            FinalizarDialogo();
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            CliqueTela();
        }
    }

    private void CliqueTela()
    {
        if (escrevendo)
        {
            CompletarTexto();
            return;
        }

        falaAtual++;

        if (falaAtual < falas.Count)
        {
            MostrarFala();
        }
        else
        {
            FinalizarDialogo();
        }
    }

    private void MostrarFala()
    {
        Fala fala = falas[falaAtual];

        nomeTexto.text = fala.personagem;

        textoAtual = fala.texto;

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        coroutine = StartCoroutine(Typewriter());
    }

    private IEnumerator Typewriter()
    {
        escrevendo = true;

        dialogoTexto.text = "";

        float ultimoSom = 0f;

        foreach (char letra in textoAtual)
        {
            dialogoTexto.text += letra;

            if (!char.IsWhiteSpace(letra) && Time.time >= ultimoSom)
            {
                if (audioSource != null && somLetra != null)
                {
                    audioSource.PlayOneShot(somLetra);
                }

                ultimoSom = Time.time + intervaloSom;
            }

            yield return new WaitForSeconds(velocidade);
        }

        escrevendo = false;

        coroutine = null;
    }

    private void CompletarTexto()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        dialogoTexto.text = textoAtual;

        escrevendo = false;
    }

    private void FinalizarDialogo()
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }

        escrevendo = false;

        DialogueProgress.Instance.ProximoDialogo();

        if (!string.IsNullOrEmpty(cenaDepoisDoDialogo))
        {
            SceneManager.LoadScene(cenaDepoisDoDialogo);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}