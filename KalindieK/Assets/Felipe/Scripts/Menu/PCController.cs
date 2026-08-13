using UnityEngine;

public class PCController : MonoBehaviour
{
    [Header("Câmera usada para clicar")]
    [SerializeField] private Camera cameraClique;

    [Header("Interface")]
    [SerializeField] private GameObject canvasDesktop;

    [Header("Luz")]
    [SerializeField] private Light luzPC;

    [Header("Distância do clique")]
    [SerializeField] private float distancia = 100f;

    private bool ligado = false;

    private void Start()
    {
        if (canvasDesktop != null)
            canvasDesktop.SetActive(false);

        if (luzPC != null)
            luzPC.enabled = false;

        Debug.Log("PCController iniciado");
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            VerificarClique();
        }
    }

    private void VerificarClique()
    {
        if (cameraClique == null)
        {
            Debug.LogError("PCController: Camera Clique não foi atribuída!");
            return;
        }

        Ray ray = cameraClique.ScreenPointToRay(Input.mousePosition);

        Debug.DrawRay(ray.origin, ray.direction * distancia, Color.red, 2f);

        if (Physics.Raycast(ray, out RaycastHit hit, distancia))
        {
            Debug.Log("Clique acertou: " + hit.collider.name);

            PCController pc = hit.collider.GetComponentInParent<PCController>();

            if (pc == this)
            {
                LigarPC();
            }
        }
    }

    public void LigarPC()
    {
        if (ligado)
            return;

        ligado = true;


        if (canvasDesktop != null)
        {
            canvasDesktop.SetActive(true);
            Debug.Log("Canvas ativo: " + canvasDesktop.activeSelf);
        }
        else
        {
            Debug.LogError("Canvas n");
        }

        if (luzPC != null)
        {
            luzPC.enabled = true;
        }
        else
        {
            Debug.LogError("Luz PC não ");
        }
    }

    public void DesligarPC()
    {
        ligado = false;

        if (canvasDesktop != null)
            canvasDesktop.SetActive(false);

        if (luzPC != null)
            luzPC.enabled = false;
    }
}