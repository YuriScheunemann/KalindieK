
using UnityEngine;

[CreateAssetMenu(fileName = "NovoDialogo", menuName = "Computador/Dialogo")]
public class ComputerDialogueSO : ScriptableObject
{
    [TextArea(2, 6)]
    public string mensagemInicial;

    public Sprite imagemInicial;

    public Opcao opcao1;

    [System.Serializable]
    public class Opcao
    {
        public string textoBotao;

        [TextArea(2, 6)]
        public string resposta;

        public Sprite imagemResposta;

        public AudioClip audioResposta;

        public ComputerDialogueSO proximoDialogo;
    }
}
