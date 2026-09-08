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
            cameraMenu.Priority = 90;

        if (cameraPC != null)
            cameraPC.Priority = 50;
    }

    public void EntrarNoPC()
    {
        if (noPC)
            return;

        noPC = true;

        Debug.Log("📷 CAMERA → PC");

        cameraMenu.Priority = 50;
        cameraPC.Priority = 90;
    }

    public void SairDoPC()
    {
        if (!noPC)
            return;

        noPC = false;

        Debug.Log("📷 CAMERA → MENU");

        cameraMenu.Priority = 90;
        cameraPC.Priority = 50;
    }
}