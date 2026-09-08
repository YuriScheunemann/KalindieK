using UnityEngine;

public class Desktop : MonoBehaviour
{
    [Header("Canvas / Desktop")]
    [SerializeField] private GameObject desktopObject;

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
    }

    // =====================================================
    // CLIQUE DIRETO NO COMPUTADOR
    // =====================================================

    private void OnMouseDown()
    {
        Debug.Log("🔥 CLIQUE NO RETROPC");

        AlternarComputador();
    }

    // =====================================================
    // LIGA / DESLIGA
    // =====================================================

    private void AlternarComputador()
    {
        isActive = !isActive;

        Debug.Log("🖥️ COMPUTADOR → " + isActive);

        // Interface
        if (desktopObject != null)
        {
            desktopObject.SetActive(isActive);
            Debug.Log("📺 INTERFACE PC → " + isActive);
        }
        else
        {
            Debug.LogError("❌ Desktop Object não está configurado!");
        }

        // Luz
        if (targetLight != null)
        {
            targetLight.enabled = isActive;

            if (isActive)
                targetLight.intensity = lightIntensity;
        }

        // Câmera
        if (alternarCamera != null)
        {
            if (isActive)
                alternarCamera.EntrarNoPC();
            else
                alternarCamera.SairDoPC();
        }
        else
        {
            Debug.LogError("❌ Alternar Camera não está configurado!");
        }
    }
}