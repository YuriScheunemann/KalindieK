using UnityEngine;

public class TimeLineManager : MonoBehaviour
{
    public MonoBehaviour playerController;  

    public void IniciarCutscene()
    {
        Debug.Log("Cutscene iniciada. Player control desativado.");
        playerController.enabled = false;
    }

    public void FinalizarCutscene()
    {
        Debug.Log("Cutscene finalizada. Player control ativado.");
        playerController.enabled = true;
    }
}
