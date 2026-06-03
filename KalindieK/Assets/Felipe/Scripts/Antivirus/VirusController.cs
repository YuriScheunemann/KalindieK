using UnityEngine;

public class VirusController : MonoBehaviour
{
    public Material virusMat;

    float glitchTimer;
    float glitchDuration;

    void Start()
    {
        virusMat = new Material(virusMat);
        virusMat.SetFloat("_Intensity", 1f);
    }

    void Update()
    {
         virusMat.SetFloat("_Intensity", 1f);
        if (GameState.Instance == null || virusMat == null) return;

        float infection = GameState.Instance.infectionLevel;

        // 🔥 se não tem vírus → limpa tudo
        if (!GameState.Instance.virusActive)
        {
            ResetVisual();
            return;
        }

        // 🔥 controla quando o glitch acontece
        glitchTimer -= Time.deltaTime;

        if (glitchTimer <= 0)
        {
            TriggerGlitch(infection);
        }
    }

    void TriggerGlitch(float intensity)
    {
        glitchTimer = Random.Range(0.3f, 1.5f - intensity);

        // duração do glitch
        glitchDuration = Random.Range(0.05f, 0.2f + intensity);

        StartCoroutine(GlitchRoutine(intensity));
    }

    System.Collections.IEnumerator GlitchRoutine(float intensity)
    {
        float t = 0;

        while (t < glitchDuration)
        {
            t += Time.deltaTime;

            float power = Random.Range(0.2f, 1f) * intensity;

            virusMat.SetFloat("_Intensity", power);
            virusMat.SetFloat("_ScanlineSpeed", Random.Range(5f, 30f));

            yield return null;
        }

        virusMat.SetFloat("_Intensity", intensity * 0.3f);
        virusMat.SetFloat("_ScanlineSpeed", 3f);
    }

    public void PulseError()
    {
        StartCoroutine(GlitchRoutine(1f));
    }

    public void ResetVisual()
    {
        StopAllCoroutines();

        virusMat.SetFloat("_Intensity", 0f);
        virusMat.SetFloat("_ScanlineSpeed", 0f);
    }
}
