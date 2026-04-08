using UnityEngine;
using UnityEngine.SceneManagement;

public class CamRay : MonoBehaviour
{
    public float distance = 5f;
    public TriggerPC currentInteract;

    private Behaviour currentOutline;

    void Update()
    {
         Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            var outline = hit.collider.GetComponent<Outline>();
            var interact = hit.collider.GetComponent<TriggerPC>();

            if (outline != null)
            {
                // Ativa outline
                if (currentOutline != outline)
                {
                    if (currentOutline != null)
                        currentOutline.enabled = false;

                    outline.enabled = true;
                    currentOutline = outline;
                    currentInteract = interact;
                }
            }
        }
        else
        {
            if (currentOutline != null)
            {
                currentOutline.enabled = false;
                currentOutline = null;
                currentInteract = null;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (currentOutline != null && currentOutline.enabled)
            {
                if (currentInteract != null)
                {
                    SceneManager.LoadScene(currentInteract.nomeCena);
                }
            }
        }
    }
}