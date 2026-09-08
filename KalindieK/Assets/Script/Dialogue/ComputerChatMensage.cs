using TMPro;
using UnityEngine;

public class ComputerChatMensage : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI texto;

    public void DefinirTexto(string mensagem)
    {
        texto.text = mensagem;
    }

    public TextMeshProUGUI Texto
    {
        get { return texto; }
    }
}