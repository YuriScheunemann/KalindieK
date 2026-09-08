using UnityEngine;
using Unity.Cinemachine;

public class AlternarCamera : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private CinemachineCamera cameraMenu;
    [SerializeField] private CinemachineCamera cameraPC;

    private bool noPC;

    private void Start()
    {
        noPC = false;

        if (cameraMenu != null)
            cameraMenu.Priority = 100;

        if (cameraPC != null)
            cameraPC.Priority = 50;
    }

    public void EntrarNoPC()
    {
        if (noPC)
            return;

        noPC = true;

        Debug.Log("📷 CAMERA → PC");

        if (cameraMenu != null)
            cameraMenu.Priority = 50;

        if (cameraPC != null)
            cameraPC.Priority = 100;
    }

    public void SairDoPC()
    {
        if (!noPC)
            return;

        noPC = false;

        Debug.Log("📷 CAMERA → MENU");

        if (cameraMenu != null)
            cameraMenu.Priority = 100;

        if (cameraPC != null)
            cameraPC.Priority = 50;
    }
}