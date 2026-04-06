using UnityEngine;

public class PCButton : MonoBehaviour
{
    public Camera cam;
    public MenuManager menuManager;

    [Header("Colliders dos botões")]
    public Collider startCollider;
    public Collider creditsCollider;
    public Collider quitCollider;

    private bool podeClicar = true; // 🔒 evita bug

    void Update()
    {
        if (!podeClicar) return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider == startCollider)
                {
                    Debug.Log("Start clicado");

                    podeClicar = false;
                    menuManager.StartGame();
                }

                else if (hit.collider == creditsCollider)
                {
                    Debug.Log("Credits clicado");

                    podeClicar = false;
                    menuManager.OpenCredits();
                }

                else if (hit.collider == quitCollider)
                {
                    Debug.Log("Quit clicado");

                    podeClicar = false;
                    menuManager.QuitGame();
                }
            }
        }
    }
}
