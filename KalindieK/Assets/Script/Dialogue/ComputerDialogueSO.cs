using UnityEngine;

[CreateAssetMenu(fileName = "NovoDialogo", menuName = "Computador/Dialogo")]
public class ComputerDialogueSO : ScriptableObject
{
    [TextArea(2, 6)]
    public string mensagemInicial;

    public Opcao opcao1;
    public Opcao opcao2;

    [System.Serializable]
    public class Opcao
    {
        public string textoBotao;

        [TextArea(2, 6)]
        public string resposta;

        public AudioClip audioResposta;

        // Deixe vazio para encerrar a conversa nessa opção
        public ComputerDialogueSO proximoDialogo;
    }
}
