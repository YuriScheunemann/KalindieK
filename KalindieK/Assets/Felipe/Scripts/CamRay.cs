using UnityEngine;
using UnityEngine.SceneManagement;

public class CamRay : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private LayerMask InteractableLayer;

    [Header("Interação")]
    [SerializeField] private TriggerPC currentTrigger;
    [SerializeField] private TriggerDialogo currentDialogue;

    [Header("Retícula")]
    [SerializeField] private GameObject reticula;

    [Header("Áudio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip interactClip;

    private Outline currentOutline;

    private void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (reticula != null)
            reticula.SetActive(false);
    }

    private void Update()
    {
        Camera cam = Camera.main;

        if (cam == null)
            return;

        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, distance, InteractableLayer))
        {
            Outline outline = hit.collider.GetComponentInParent<Outline>();
            TriggerPC trigger = hit.collider.GetComponentInParent<TriggerPC>();
            TriggerDialogo dialogue = hit.collider.GetComponentInParent<TriggerDialogo>();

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

                if (reticula != null && !reticula.activeSelf)
                    reticula.SetActive(true);
            }
            else
            {
                LimparInteracao();
            }
        }
        else
        {
            LimparInteracao();
        }

        if (Input.GetMouseButtonDown(0))
        {
            Interagir();
        }
    }

    private void Interagir()
    {
        if (currentDialogue != null)
        {
            TocarSom();

            currentDialogue.AbrirDialogo();

            return;
        }

        if (currentTrigger != null)
        {
            TocarSom();

            SceneManager.LoadScene(currentTrigger.nomeCena);
        }
    }

    private void TocarSom()
    {
        if (audioSource != null && interactClip != null)
            audioSource.PlayOneShot(interactClip);
    }

    private void LimparInteracao()
    {
        if (currentOutline != null)
        {
            currentOutline.enabled = false;
            currentOutline = null;
        }

        currentTrigger = null;
        currentDialogue = null;

        if (reticula != null && reticula.activeSelf)
            reticula.SetActive(false);
    }
}