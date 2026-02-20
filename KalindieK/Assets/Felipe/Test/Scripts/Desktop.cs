using UnityEngine;
using System.Collections;

public class Desktop : MonoBehaviour, IFlicked
{
    [Header("Desktop")]
    public GameObject DesktopObject;

    [Header("Light Flicker")]
    public Light targetLight;
    public float minIntensity = 0.2f;
    public float maxIntensity = 1.5f;
    public float flickSpeed = 0.05f;

    public InteractPC interactPC;

    private bool isActive = false;
    private Coroutine flickCoroutine;

    void Start()
    {
        DesktopObject.SetActive(false);
    }

    void OnMouseDown()
    {
        ToggleComputador();
    }

    void ToggleComputador()
    {
        isActive = !isActive;
        DesktopObject.SetActive(isActive);

        if (isActive)
            Flicked();
        else
            UnFlicked();
    }

    public void Flicked()
    {
        if (flickCoroutine == null)
            flickCoroutine = StartCoroutine(FlickRoutine());
    }

    public void UnFlicked()
    {
        if (flickCoroutine != null)
        {
            StopCoroutine(flickCoroutine);
            flickCoroutine = null;
            targetLight.intensity = maxIntensity;
        }
    }

    IEnumerator FlickRoutine()
    {
        while (true)
        {
            targetLight.intensity = Random.Range(minIntensity, maxIntensity);
            yield return new WaitForSeconds(flickSpeed);
        }
    }
}