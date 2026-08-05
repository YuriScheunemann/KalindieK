using UnityEngine;
using System.Collections;

public class Desktop : MonoBehaviour, IFlicked
{
    [Header("Desktop")]
    [SerializeField] private GameObject desktopObject;

    [Header("Light Flicker")]
    [SerializeField] private Light targetLight;
    [SerializeField] private float minIntensity = 0.2f;
    [SerializeField] private float maxIntensity = 1.5f;
    [SerializeField] private float flickSpeed = 0.05f;

    [Header("Camera")]
    [SerializeField] private Camera cameraPC;
    [SerializeField] private Camera cinemachine2;

    private bool isActive;
    private Coroutine flickCoroutine;

    private void Start()
    {
        desktopObject.SetActive(false);
    }

    public void ToggleComputador()
    {
        isActive = !isActive;

        desktopObject.SetActive(isActive);

        if (isActive)
        {
            cinemachine2.gameObject.SetActive(false);
            cameraPC.gameObject.SetActive(true);

            Flicked();
        }
        else
        {
            cameraPC.gameObject.SetActive(false);
            cinemachine2.gameObject.SetActive(true);

            UnFlicked();
        }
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
        }

        targetLight.intensity = maxIntensity;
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