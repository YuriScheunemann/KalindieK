using UnityEngine;

public class InteractPC : MonoBehaviour
{
    [SerializeField] private Camera interactCamera;
    [SerializeField] private float rayDistance = 100f;

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = interactCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            if (hit.collider.TryGetComponent(out Desktop desktop))
            {
                desktop.ToggleComputador();
            }
        }
    }
}