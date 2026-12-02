using UnityEngine;

public class PainelEmailAbrir : MonoBehaviour
{
    [SerializeField] private ComputerDialogueManager manager;
    [SerializeField] private ComputerDialogueSO dialogoInicial;

    private void OnEnable()
    {
        if (manager == null || dialogoInicial == null)
        {           
            return;
        }
        manager.LimparChat();
        manager.AbrirDialogo(dialogoInicial);
    }
}