using UnityEngine;

[System.Serializable]
public class Choice
{
    public string textoJogador;
    [TextArea]
    public string respostaNPC;
}

[CreateAssetMenu(menuName = "Chat/Conversation")]
public class ConversationSO : ScriptableObject
{
    public Choice[] choices;
}