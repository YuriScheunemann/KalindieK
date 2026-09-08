using UnityEngine;

public class PCButton : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private Camera cameraMenu;
    [SerializeField] private Camera cameraCredits;

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;

    [Header("Painel")]
    [SerializeField] private GameObject creditsPanel;

    [Header("Colliders")]
    [SerializeField] private Collider startCollider;
    [SerializeField] private Collider creditsCollider;
    [SerializeField] private Collider quitCollider;

    private void Start()
    {
        cameraMenu.enabled = true;
        cameraCredits.enabled = false;

        if (creditsPanel != null)
            creditsPanel.SetActive(false);

        AtualizarCameraDoCanvas(cameraMenu);
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = cameraMenu.enabled
            ? cameraMenu.ScreenPointToRay(Input.mousePosition)
            : cameraCredits.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider == startCollider)
            {
                StartButton();
            }
            else if (hit.collider == creditsCollider)
            {
                CreditsButton();
            }
            else if (hit.collider == quitCollider)
            {
                QuitButton();
            }
        }
    }

    private void CreditsButton()
    {
        Debug.Log("📖 ABRINDO CRÉDITOS");

        if (creditsPanel != null)
            creditsPanel.SetActive(true);

        // Troca a câmera
        cameraMenu.enabled = false;
        cameraCredits.enabled = true;

        // Faz o Canvas usar a câmera atual
        AtualizarCameraDoCanvas(cameraCredits);
    }

    private void AtualizarCameraDoCanvas(Camera cameraAtual)
    {
        if (canvas != null)
        {
            canvas.worldCamera = cameraAtual;
        }
    }

    private void StartButton()
    {
        Debug.Log("START");
    }

    private void QuitButton()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}