using UnityEngine;

[CreateAssetMenu(fileName = "NovoDialogoPC", menuName = "Dialogo/Computer Dialogue")]
public class ComputerDialogueSO : ScriptableObject
{
    [System.Serializable]
    public class Opcao
    {
        [Header("O que o jogador fala")]
        [TextArea(2, 5)]
        public string falaJogador;

        [Header("Resposta do programa")]
        [TextArea(2, 5)]
        public string resposta;

        [Header("Som da resposta")]
        public AudioClip audioResposta;
    }

    [Header("Identificação")]
    public string nomePessoa;

    [Header("Opções")]
    public Opcao opcao1;
    public Opcao opcao2;
}