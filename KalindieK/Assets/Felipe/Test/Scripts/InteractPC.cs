using UnityEngine;

public class InteractPC : MonoBehaviour
{

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Desktop desktop = hit.transform.GetComponent<Desktop>();

                if (desktop != null)
                {
                    desktop.ToggleComputador();
                }
            }
        }
    }
}