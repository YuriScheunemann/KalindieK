using System.IO;
using UnityEngine;

public class ComputerDialogueTrigger : MonoBehaviour
{
    [Header("Diálogo")]
    [SerializeField] private ComputerDialogueSO dialogo;

    [Header("Estado")]
    [SerializeField] private bool conversaLiberada = false;

    [Header("Manager")]
    [SerializeField] private ComputerDialogueManager dialogueManager;
    [SerializeField] private PostsMoneyScriptableObjects config;

    private void Start()
    {
        if(config.newGameEmail)
            File.Delete(Application.persistentDataPath + "/email.json");
        if (File.Exists(Application.persistentDataPath + "/email.json"))
            dialogueManager.LoadEmail();
        else
            config.newGameEmail = false;
    }
    public void LiberarConversa()
    {
        conversaLiberada = true;
    }

    public void AbrirConversa()
    {
        if (!conversaLiberada)
        {
            return;
        }

        dialogueManager.AbrirDialogo(dialogo);
    }

    public bool ConversaLiberada()
    {
        return conversaLiberada;
    }
}