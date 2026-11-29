using UnityEngine;
using UnityEngine.UI;

public class VirusController : MonoBehaviour
{
    [Header("Overlay")]
    [SerializeField] private Image virusPanel;

    [Header("Material")]
    [SerializeField] private Material virusMat;

    [Header("Alpha")]
    [SerializeField, Range(0f, 255f)]
    private float maxAlpha = 255f;

    private Material runtimeMaterial;

    void Start()
    {
        if (virusPanel == null)
            virusPanel = GetComponent<Image>();

        if (virusPanel == null)
        {
            Debug.LogError("VIRUS: Image não encontrado!");
            return;
        }

        if (virusMat == null)
        {
            Debug.LogError("VIRUS: MaterialVirus não foi colocado!");
            return;
        }

        // Cria uma cópia do material
        runtimeMaterial = new Material(virusMat);

        // Coloca o material no Overlay
        virusPanel.material = runtimeMaterial;

        // Começa completamente invisível
        SetAlpha255(0f);

        // Shader funcionando
        runtimeMaterial.SetFloat("_Intensity", 1f);
        runtimeMaterial.SetFloat("_ScanlineSpeed", 3f);
    }

    void Update()
    {
        if (GameState.Instance == null)
            return;

        if (virusPanel == null)
            return;

        float infection = GameState.Instance.infectionLevel;

        // =========================================
        // ALPHA 0 → 255
        // =========================================

        float alpha255 = infection * maxAlpha;

        SetAlpha255(alpha255);

        // =========================================
        // GLITCH
        // =========================================

        if (runtimeMaterial != null)
        {
            runtimeMaterial.SetFloat("_Intensity", 1f);

            runtimeMaterial.SetFloat(
                "_ScanlineSpeed",
                Mathf.Lerp(3f, 30f, infection)
            );
        }

     /*   Debug.Log(
            "VIRUS | Infecção: " +
            infection +
            " | Alpha: " +
            alpha255 +
            "/255"
        );*/
    }

    // =========================================
    // CONVERTE 0-255 PARA 0-1
    // =========================================

    void SetAlpha255(float alpha255)
    {
        alpha255 = Mathf.Clamp(
            alpha255,
            0f,
            255f
        );

        Color color = virusPanel.color;

        color.a = alpha255 / 255f;

        virusPanel.color = color;
    }

    void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}