using UnityEngine;

public class TriggerDialogo : MonoBehaviour
{
    [TextArea(2,5)]
    public string[] falas;

    public DialogueManager dialogueManager;

    [Header("Animacao")]
    public Animator anim;

    private bool dialogoFinalizado;

    public void AbrirDialogo()
    {
        // JA TERMINOU
        if (dialogoFinalizado)
            return;

        if (anim != null)
            anim.SetBool("Talking", true);

        dialogueManager.IniciarDialogo(falas, this);
    }

    public void FinalizarDialogo()
    {
        dialogoFinalizado = true;

        if (anim != null)
        {
            anim.SetBool("Talking", false);

            // VOLTA PRO IDLE IMEDIATAMENTE
            anim.Play("Idle", 0, 0f);
        }
    }
}