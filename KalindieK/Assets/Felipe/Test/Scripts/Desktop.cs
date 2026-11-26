using UnityEngine;

public class Desktop : MonoBehaviour
{
    [Header("Canvas / Desktop")]
    [SerializeField] private GameObject desktopObject;

    [Header("PC Button")]
    [SerializeField] private PCButton pcButton;

    [Header("Luz")]
    [SerializeField] private Light targetLight;

    [Header("Intensidade da Luz")]
    [SerializeField] private float lightIntensity = 1.5f;

    [Header("Alternar Câmera")]
    [SerializeField] private AlternarCamera alternarCamera;

    private bool isActive;

    private void Start()
    {
        isActive = false;

        if (desktopObject != null)
            desktopObject.SetActive(false);

        if (targetLight != null)
        {
            targetLight.enabled = false;
            targetLight.intensity = lightIntensity;
        }

        if (pcButton != null)
            pcButton.DesativarCanvas();
    }

    private void OnMouseDown()
    {
        // Só liga uma vez, não desliga mais
        if (isActive)
            return;

        isActive = true;

        if (desktopObject != null)
            desktopObject.SetActive(true);

        if (targetLight != null)
        {
            targetLight.enabled = true;
            targetLight.intensity = lightIntensity;
        }

        // Troca a câmera, desativa os colliders e já chama pcButton.AtivarCanvas()
        if (alternarCamera != null)
            alternarCamera.EntrarNoPC();
    }
}