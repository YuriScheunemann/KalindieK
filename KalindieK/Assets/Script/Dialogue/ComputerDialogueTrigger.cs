using UnityEngine;

public class ComputerDialogueTrigger : MonoBehaviour
{
    [Header("Diálogo")]
    [SerializeField] private ComputerDialogueSO dialogo;

    [Header("Estado")]
    [SerializeField] private bool conversaLiberada = false;

    [Header("Manager")]
    [SerializeField] private ComputerDialogueManager dialogueManager;

    public void LiberarConversa()
    {
        conversaLiberada = true;

        Debug.Log("Conversa do computador liberada!");
    }

    public void AbrirConversa()
    {
        if (!conversaLiberada)
        {
            Debug.Log("Essa conversa ainda não está liberada.");
            return;
        }

        dialogueManager.AbrirDialogo(dialogo);
    }

    public bool ConversaLiberada()
    {
        return conversaLiberada;
    }
}