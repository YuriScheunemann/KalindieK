[System.Serializable]
public class DialogueNode
{
    public string npcMessage;
    public ChoiceNode[] choices;
}

[System.Serializable]
public class ChoiceNode
{
    public string texto;
    public DialogueNode proximoNo;
}