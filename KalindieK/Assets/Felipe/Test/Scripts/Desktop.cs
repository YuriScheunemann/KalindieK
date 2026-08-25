using UnityEngine;

public class Desktop : MonoBehaviour, IFlicked
{
    [Header("Canvas / Desktop")]
    [SerializeField] private GameObject desktopObject;

    [Header("Luz")]
    [SerializeField] private Light targetLight;

    [Header("Intensidade da Luz")]
    [SerializeField] private float lightIntensity = 1.5f;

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
    }

    public void ToggleComputador()
    {
        isActive = !isActive;

        // Canvas/Desktop
        if (desktopObject != null)
            desktopObject.SetActive(isActive);

        // Luz
        if (targetLight != null)
        {
            targetLight.enabled = isActive;

            if (isActive)
                targetLight.intensity = lightIntensity;
        }
    }

    public void Flicked()
    {
        if (!isActive)
            ToggleComputador();
    }

    public void UnFlicked()
    {
        isActive = false;

        if (desktopObject != null)
            desktopObject.SetActive(false);

        if (targetLight != null)
            targetLight.enabled = false;
    }
}