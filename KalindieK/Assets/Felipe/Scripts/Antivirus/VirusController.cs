using UnityEngine;
using UnityEngine.UI;

public class VirusController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image virusPanel;

    [Header("Material")]
    [SerializeField] private Material virusMat;

    private Material runtimeMaterial;

    void Start()
    {
        if (virusPanel == null)
            virusPanel = GetComponent<Image>();

        if (virusPanel == null)
        {
            Debug.LogError("VIRUS: Não encontrei o Image/Panel!");
            return;
        }

        if (virusMat == null)
        {
            Debug.LogError("VIRUS: MaterialVirus não foi colocado!");
            return;
        }

        runtimeMaterial = new Material(virusMat);

        virusPanel.material = runtimeMaterial;

        runtimeMaterial.SetFloat("_Intensity", 0f);
        runtimeMaterial.SetFloat("_ScanlineSpeed", 0f);

        Debug.Log("VIRUS: Material runtime criado!");
        Debug.Log("VIRUS: Material usado pelo Image = " + virusPanel.material.name);
    }

    void Update()
    {
        if (GameState.Instance == null)
            return;

        if (runtimeMaterial == null)
            return;

        float infection = GameState.Instance.infectionLevel;

        if (!GameState.Instance.virusActive)
        {
            runtimeMaterial.SetFloat("_Intensity", 0f);
            runtimeMaterial.SetFloat("_ScanlineSpeed", 0f);
            return;
        }
        runtimeMaterial.SetFloat("_Intensity", 1f);


        runtimeMaterial.SetFloat("_Intensity", infection);


        runtimeMaterial.SetFloat(
            "_ScanlineSpeed",
            Mathf.Lerp(3f, 30f, infection)
        );

        // TESTE
        Debug.Log(
            "VIRUS | Infection: " +
            infection +
            " | Intensity: " +
            runtimeMaterial.GetFloat("_Intensity")
        );
    }

    void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}