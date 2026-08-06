using UnityEngine;

public class InteractPC : MonoBehaviour
{
    [SerializeField] private Camera gameplayCamera;

    void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = gameplayCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            PCController pc = hit.collider.GetComponentInParent<PCController>();

            if (pc != null)
            {
            }
        }
    }
}