using UnityEngine;

public class VirusEventManager : MonoBehaviour
{
    public static VirusEventManager Instance;

    public bool virusActive = false;

    public VirusPopUp virusPopup; 

    void Awake()
    {
        Instance = this;
    }

    public void StartVirus()
    {
        virusActive = true;
        Debug.Log("Virus INICIADO");

        if (virusPopup != null)
            virusPopup.ShowPopup(); // <- CHAMA O POPUP
    }

    public void EndVirus()
    {
        virusActive = false;
        Debug.Log("Virus FINALIZADO");
    }
}
