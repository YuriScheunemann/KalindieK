using UnityEngine;

public class PatronActivation : MonoBehaviour
{
    [SerializeField] private MissaoNotificacao missaoNotificacao;
    [SerializeField] private GameObject patronPanel;
    [SerializeField] private GameObject patronActivationButton;
    public void BtnPressed()
    {
        if (missaoNotificacao.IsQuestAccepted())
            patronPanel.SetActive(true);
    }
    public void ClosePanel()
    {
        patronPanel.SetActive(false);
        if (missaoNotificacao.IsQuestAccepted())
            patronActivationButton.SetActive(true);
    }
}
