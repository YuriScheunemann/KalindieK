using UnityEngine;
using Unity.Cinemachine;

public class AlternarCamera : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private CinemachineCamera cameraMenu;
    [SerializeField] private CinemachineCamera cameraPC;

    [Header("Desktop")]
    [SerializeField] private Desktop desktop;

    private bool noPC = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Alternar();
        }
    }

    public void Alternar()
    {
        noPC = !noPC;

        if (noPC)
        {
            cameraMenu.Priority = 50    ;
            cameraPC.Priority = 100;
        }
        else
        {
            cameraMenu.Priority = 100;
            cameraPC.Priority = 50;
        }

        if (desktop != null)
            desktop.ToggleComputador();
    }
}