using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuNavigation : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject painelMain;
    [SerializeField] private GameObject painelCreditos;

    [Header("Câmeras do Menu")]
    [SerializeField] private Camera[] menuCameras;

    [Header("Câmera dos Créditos")]
    [SerializeField] private Camera creditsCamera;

    [Header("Render Texture PSX")]
    [SerializeField] private RenderTexture psxTexture;

    [Header("Highlights")]
    [SerializeField] private GameObject[] menuHighlights;
    [SerializeField] private GameObject backHighlight;

    private int index;
    private bool emCreditos;

    void Start()
    {
        painelMain.SetActive(true);
        painelCreditos.SetActive(false);

        foreach (Camera cam in menuCameras)
        {
            cam.targetTexture = psxTexture;
            cam.enabled = true;
            cam.gameObject.SetActive(true);
        }

        creditsCamera.targetTexture = psxTexture;
        creditsCamera.enabled = false;
        creditsCamera.gameObject.SetActive(false);

        AtualizarHighlights();
    }

    void Update()
    {
        if (emCreditos)
        {
            if (Input.GetKeyDown(KeyCode.Return))
                FecharCreditos();

            return;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            index = (index + 1) % menuHighlights.Length;
            AtualizarHighlights();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            index--;

            if (index < 0)
                index = menuHighlights.Length - 1;

            AtualizarHighlights();
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            switch (index)
            {
                case 0:
                    SceneManager.LoadScene("GameBedroom");
                    break;

                case 1:
                    AbrirCreditos();
                    break;

                case 2:
                    Application.Quit();
                    break;
            }
        }
    }

    void AbrirCreditos()
    {
        emCreditos = true;

        painelMain.SetActive(false);
        painelCreditos.SetActive(true);

        // Liga primeiro a câmera dos créditos
        creditsCamera.targetTexture = psxTexture;
        creditsCamera.gameObject.SetActive(true);
        creditsCamera.enabled = true;

        // Depois desliga as outras
        foreach (Camera cam in menuCameras)
        {
            cam.enabled = false;
            cam.gameObject.SetActive(false);
        }

        AtualizarHighlights();
    }

    void FecharCreditos()
    {
        emCreditos = false;

        painelCreditos.SetActive(false);
        painelMain.SetActive(true);

        foreach (Camera cam in menuCameras)
        {
            cam.targetTexture = psxTexture;
            cam.gameObject.SetActive(true);
            cam.enabled = true;
        }

        creditsCamera.enabled = false;
        creditsCamera.gameObject.SetActive(false);

        index = 1;

        AtualizarHighlights();
    }

    void AtualizarHighlights()
    {
        for (int i = 0; i < menuHighlights.Length; i++)
        {
            if (menuHighlights[i] != null)
                menuHighlights[i].SetActive(!emCreditos && i == index);
        }

        if (backHighlight != null)
            backHighlight.SetActive(emCreditos);
    }
}