using System.Collections;
using TMPro;
using UnityEngine;

public class ChatManager : MonoBehaviour
{
    [System.Serializable]
    public class Escolha
    {
        public string textoJogador;

        [TextArea(2,5)]
        public string respostaNPC;
    }

    [Header("Configuração")]
    public Escolha[] escolhas;

    [Header("UI")]
    public Transform chatContent;

    [Header("Prefabs")]
    public GameObject mensagemJogadorPrefab;
    public GameObject mensagemNPCPrefab;

    public void Escolher(int index)
    {
        if (index < 0 || index >= escolhas.Length)
            return;

        StartCoroutine(ProcessarEscolha(index));
    }

    IEnumerator ProcessarEscolha(int index)
    {
        AdicionarMensagemJogador(escolhas[index].textoJogador);

        yield return new WaitForSeconds(1f);

        AdicionarMensagemNPC(escolhas[index].respostaNPC);
    }

    void AdicionarMensagemJogador(string texto)
    {
        GameObject msg = Instantiate(
            mensagemJogadorPrefab,
            chatContent
        );

        TMP_Text txt = msg.GetComponentInChildren<TMP_Text>();

        if (txt != null)
            txt.text = texto;
    }

    void AdicionarMensagemNPC(string texto)
    {
        GameObject msg = Instantiate(
            mensagemNPCPrefab,
            chatContent
        );

        TMP_Text txt = msg.GetComponentInChildren<TMP_Text>();

        if (txt != null)
            txt.text = texto;
    }
}