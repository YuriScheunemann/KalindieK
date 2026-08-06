using UnityEngine;
using UnityEngine.SceneManagement;

public class CamRay : MonoBehaviour
{
    public float distance = 5f;

    public TriggerPC currentTrigger;
    public TriggerDialogo currentDialogue;

    public GameObject reticula;

    private Outline currentOutline;

    public LayerMask InteractableLayer;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip interactClip;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0));

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, distance, InteractableLayer))
        {
            var outline = hit.collider.GetComponentInParent<Outline>();

            var trigger = hit.collider.GetComponentInParent<TriggerPC>();

            var dialogue = hit.collider.GetComponentInParent<TriggerDialogo>();


            if (outline != null)
            {
                if (currentOutline != outline)
                {
                    if (currentOutline != null)
                        currentOutline.enabled = false;

                    outline.enabled = true;

                    currentOutline = outline;
                }

                currentTrigger = trigger;
                currentDialogue = dialogue;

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
            }

            currentTrigger = null;
            currentDialogue = null;

            if (reticula.activeSelf)
                reticula.SetActive(false);
        }

        // CLICK
        if (Input.GetMouseButtonDown(0))
        {
            if (currentDialogue != null)
            {
                audioSource.PlayOneShot(interactClip);
                currentDialogue.AbrirDialogo();
                return;
            }

            if (currentTrigger != null)
            {
                audioSource.PlayOneShot(interactClip);
                SceneManager.LoadScene(currentTrigger.nomeCena);
            }
        }
    }
}
