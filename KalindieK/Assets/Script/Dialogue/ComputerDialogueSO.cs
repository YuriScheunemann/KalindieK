using UnityEngine;

[CreateAssetMenu(fileName = "NovoDialogoPC", menuName = "Dialogo/Computer Dialogue")]
public class ComputerDialogueSO : ScriptableObject
{
    [Header("Primeira mensagem da IA")]
    [TextArea(2, 5)]
    public string mensagemInicial;


    [System.Serializable]
    public class Opcao
    {
        [Header("Texto que aparece no botão")]
        [TextArea(2, 5)]
        public string textoBotao;

        [Header("Resposta do programa")]
        [TextArea(2, 5)]
        public string resposta;

        public AudioClip audioResposta;

        [Header("Próximo momento")]
        public ComputerDialogueSO proximoDialogo;
    }


    public string nomePessoa;

    public Opcao opcao1;

    public Opcao opcao2;
}