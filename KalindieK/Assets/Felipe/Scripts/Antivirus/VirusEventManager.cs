using UnityEngine;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    public bool virusActive = false;

    public VirusPopUp popup;

    void Awake()
    {
        Instance = this;
    }

    public void StartVirus()
    {
        virusActive = true;

        Debug.Log("Virus iniciado");

        GameState.Instance.SaveCheckpoint();

        if (popup != null)
            popup.ShowPopup();
    }

    public void EndVirus()
    {
        virusActive = false;
        Debug.Log("Virus finalizado");
    }
}
