using UnityEngine;
using Unity.Cinemachine;

public class AlternarCamera : MonoBehaviour
{
    public CinemachineCamera camera1;
    public CinemachineCamera camera2;

    private bool isCam1Active = true;

    void Update()
    {
        // Detecta clique com o botão esquerdo do mouse
        if (Input.GetMouseButtonDown(0))
        {
            ToggleCameras();
        }
    }

    void ToggleCameras()
    {
        if (isCam1Active)
        {
            // Cam2 vira a principal, Cam1 vira secundária
            camera1.Priority = 5;
            camera2.Priority = 10;
        }
        else
        {
            // Cam1 vira a principal, Cam2 vira secundária
            camera1.Priority = 10;
            camera2.Priority = 5;
        }

        isCam1Active = !isCam1Active;
    }
}
