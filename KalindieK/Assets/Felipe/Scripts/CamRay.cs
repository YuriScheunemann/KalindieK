using UnityEngine;
using UnityEngine.SceneManagement;

public class CamRay : MonoBehaviour
{
    public float distance = 5f;
    public TriggerPC currentInteract;
    public GameObject reticula;

    private Outline currentOutline;
    public LayerMask InteractableLayer;

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance, InteractableLayer))
        {
            Debug.Log("ACERTOU: " + hit.collider.name);

         var outline = hit.collider.GetComponentInParent<Outline>();
            var interact = hit.collider.GetComponentInParent<TriggerPC>();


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
                
                if (!reticula.activeSelf)
                    reticula.SetActive(true);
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

              if (reticula.activeSelf)
                reticula.SetActive(false);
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
