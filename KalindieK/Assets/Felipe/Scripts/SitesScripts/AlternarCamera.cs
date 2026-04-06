using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.EventSystems;

public class AlternarCamera : MonoBehaviour
{
    public CinemachineCamera camera1;
    public CinemachineCamera camera2;

    [Header("Desktop")]
    public Desktop desktop;  

    private bool jaFoi = false;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            if (!jaFoi)
            {
                AtivarTudo();
            }
        }
    }

    void AtivarTudo()
    {
        camera1.Priority = 5;
        camera2.Priority = 10;

        if (desktop != null)
        {
            desktop.ToggleComputador();
        }

    }
}
