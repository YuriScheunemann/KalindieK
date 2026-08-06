using UnityEngine;

public class PCController : MonoBehaviour
{
    [Header("Câmeras")]
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private Camera cameraPC;

    [Header("Desktop")]
    [SerializeField] private GameObject desktopCanvas;

    [Header("Luz do Monitor")]
    [SerializeField] private Light monitorLight;
    [SerializeField] private float minIntensity = 0.4f;
    [SerializeField] private float maxIntensity = 1.3f;
    [SerializeField] private float flickSpeed = 0.05f;

    private bool ligado;
    private Coroutine flickRoutine;

    void Start()
    {
        gameplayCamera.enabled = true;

        cameraPC.enabled = false;
        cameraPC.gameObject.SetActive(false);

        desktopCanvas.SetActive(false);

        monitorLight.intensity = maxIntensity;
    }

    private void OnMouseDown()
    {
        Debug.Log("Clique no PC");
    }

    public void LigarPC()
    {
        ligado = true;

        gameplayCamera.enabled = false;

        cameraPC.gameObject.SetActive(true);
        cameraPC.enabled = true;

        desktopCanvas.SetActive(true);

        if (flickRoutine == null)
            flickRoutine = StartCoroutine(Flick());
    }

    public void DesligarPC()
    {
        ligado = false;

        gameplayCamera.enabled = true;

        cameraPC.enabled = false;
        cameraPC.gameObject.SetActive(false);

        desktopCanvas.SetActive(false);

        if (flickRoutine != null)
        {
            StopCoroutine(flickRoutine);
            flickRoutine = null;
        }

        monitorLight.intensity = maxIntensity;
    }

    System.Collections.IEnumerator Flick()
    {
        while (true)
        {
            monitorLight.intensity = Random.Range(minIntensity, maxIntensity);
            yield return new WaitForSeconds(flickSpeed);
        }
    }
}