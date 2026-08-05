using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    [System.Serializable]
    public class Escolha
    {
        [Header("Mensagem do Jogador")]
        public string textoJogador;

        [Header("Resposta do NPC")]
        [TextArea(2, 5)]
        public string respostaNPC;
    }

    [Header("Escolhas")]
    public List<Escolha> escolhas = new();

    [Header("Chat")]
    public Transform chatContent;

    [Header("Mensagens")]
    public GameObject mensagemJogadorPrefab;
    public GameObject mensagemNPCPrefab;

    [Header("Botões")]
    public Transform escolhasContent;
    public GameObject botaoEscolhaPrefab;

    [Header("Config")]
    public float tempoRespostaNPC = 1f;

    private bool esperandoResposta;

    private void Start()
    {
        chatContent.SetAsLastSibling();
        CriarBotoes();
    }

    public void CriarBotoes()
    {
        foreach (Transform filho in escolhasContent)
        {
            Destroy(filho.gameObject);
        }

        for (int i = 0; i < escolhas.Count; i++)
        {
            int index = i;

            GameObject botao = Instantiate(
                botaoEscolhaPrefab,
                escolhasContent
            );

            RectTransform rt = botao.GetComponent<RectTransform>();

            rt.localScale = Vector3.one;
            rt.anchoredPosition = Vector2.zero;

            botao.transform.SetAsLastSibling();

            TMP_Text txt =
                botao.GetComponentInChildren<TMP_Text>();

            if (txt != null)
            {
                txt.text = escolhas[index].textoJogador;
            }

            Button btn = botao.GetComponent<Button>();

            if (btn != null)
            {
                btn.onClick.AddListener(() =>
                {
                    Escolher(index);
                });
            }
        }

        Canvas.ForceUpdateCanvases();
    }

    public void Escolher(int index)
    {
        if (esperandoResposta)
            return;

        StartCoroutine(ProcessarEscolha(index));
    }

    IEnumerator ProcessarEscolha(int index)
    {
        esperandoResposta = true;

        AdicionarMensagemJogador(
            escolhas[index].textoJogador
        );

        yield return new WaitForSeconds(
            tempoRespostaNPC
        );

        AdicionarMensagemNPC(
            escolhas[index].respostaNPC
        );

        esperandoResposta = false;
    }

    void AdicionarMensagemJogador(string texto)
    {
        GameObject msg = Instantiate(
            mensagemJogadorPrefab,
            chatContent
        );

        RectTransform rt =
            msg.GetComponent<RectTransform>();

        if (rt != null)
        {
            rt.localScale = Vector3.one;
            rt.anchoredPosition = Vector2.zero;
        }

        msg.transform.SetAsLastSibling();

        TMP_Text txt =
            msg.GetComponentInChildren<TMP_Text>();

        if (txt != null)
        {
            txt.text = texto;
        }

        Canvas.ForceUpdateCanvases();
    }

    void AdicionarMensagemNPC(string texto)
    {
        GameObject msg = Instantiate(
            mensagemNPCPrefab,
            chatContent
        );

        RectTransform rt =
            msg.GetComponent<RectTransform>();

        if (rt != null)
        {
            rt.localScale = Vector3.one;
            rt.anchoredPosition = Vector2.zero;
        }

        msg.transform.SetAsLastSibling();

        TMP_Text txt =
            msg.GetComponentInChildren<TMP_Text>();

        if (txt != null)
        {
            txt.text = texto;
        }

        Canvas.ForceUpdateCanvases();
    }
}