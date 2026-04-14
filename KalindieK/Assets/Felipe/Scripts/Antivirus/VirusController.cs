using UnityEngine;

public class VirusController : MonoBehaviour
{
    public Material virusMat;

    float current;
    float velocity;

    float extraPulse = 0f;

    void Update()
    {
        float target = GameState.Instance.infectionLevel;

        // suaviza crescimento
        current = Mathf.SmoothDamp(current, target, ref velocity, 0.6f);

        // pulso quando erra
        extraPulse = Mathf.Lerp(extraPulse, 0, Time.deltaTime * 3f);

        float final = current + extraPulse;

        virusMat.SetFloat("_Intensity", final);

        // efeitos extras ficando mais agressivos
        virusMat.SetFloat("_ScanlineSpeed", 3 + final * 15);
    }

    public void PulseError()
    {
        extraPulse = 0.3f; // pico rápido
    }
}
