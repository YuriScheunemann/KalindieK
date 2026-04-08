using UnityEngine;
using UnityEngine.SceneManagement;

public class CamRay : MonoBehaviour
{
    public float distance = 5f;

    private Behaviour currentOutline;

    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance))
        {
            var outline = hit.collider.GetComponent<Behaviour>();

            if (outline != null)
            {
                if (currentOutline != outline)
                {
                    if (currentOutline != null)
                        currentOutline.enabled = false;

                    outline.enabled = true;
                    currentOutline = outline;
                }

                if (Input.GetMouseButtonDown(0))
                {
                    var interact = hit.collider.GetComponent<TriggerPC>();

                    if (interact != null)
                    {
                        SceneManager.LoadScene(interact.nomeCena);
                    }
                }
            }
        }
        else
        {
            if (currentOutline != null)
            {
                currentOutline.enabled = false;
                currentOutline = null;
            }
        }
    }
}