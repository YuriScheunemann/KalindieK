using UnityEngine;

public class VirusController : MonoBehaviour
{
    public Material virusMat;

    float current;
    float velocity;

    float extraPulse = 0f;

    void Update()
    {
        if (GameState.Instance == null || virusMat == null) return;

    float target = GameState.Instance.infectionLevel;

    current = Mathf.SmoothDamp(current, target, ref velocity, 0.6f);
    extraPulse = Mathf.Lerp(extraPulse, 0, Time.deltaTime * 3f);

    float final = current + extraPulse;

    virusMat.SetFloat("_Intensity", final);
    virusMat.SetFloat("_ScanlineSpeed", 3 + final * 15);
    }

    public void PulseError()
    {
        extraPulse = 0.3f; // pico rápido
    }
}
