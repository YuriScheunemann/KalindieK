using UnityEngine;
using Unity.Cinemachine;

public class AlternarCamera : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private CinemachineCamera cameraMenu;
    [SerializeField] private CinemachineCamera cameraPC;

    private bool noPC;
    private bool jaEntrouNoPC; 

    private void Start()
    {
        noPC = false;
        jaEntrouNoPC = false;

        if (cameraMenu != null)
            cameraMenu.Priority = 90;

        if (cameraPC != null)
            cameraPC.Priority = 50;
    }

    public void EntrarNoPC()
    {
        if (noPC || jaEntrouNoPC)
            return;

        noPC = true;
        jaEntrouNoPC = true;  

        cameraMenu.Priority = 50;
        cameraPC.Priority = 90;
    }

    public void SairDoPC()
    {
        if (!noPC || jaEntrouNoPC)
            return;

        noPC = false;

        cameraMenu.Priority = 90;
        cameraPC.Priority = 50;
    }
}