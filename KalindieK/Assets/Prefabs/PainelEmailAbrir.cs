using UnityEngine;

public class PainelEmailAbrir : MonoBehaviour
{
    [SerializeField] private ComputerDialogueManager manager;
    [SerializeField] private ComputerDialogueSO dialogoInicial;

    private void OnEnable()
    {
        Debug.Log("PanelEmail abriu, chamando AbrirDialogo");

        if (manager == null || dialogoInicial == null)
        {
            Debug.LogError("PainelEmailAbrir: manager ou dialogoInicial não atribuído!");
            return;
        }

        manager.LimparChat();
        manager.AbrirDialogo(dialogoInicial);
    }
}