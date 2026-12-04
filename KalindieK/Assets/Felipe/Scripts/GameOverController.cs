using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using System.IO;

[System.Serializable]
public class HaveGameOver
{
    public bool haveGameOver = true;
    public HaveGameOver(bool haveGameOver)
    {
        this.haveGameOver = haveGameOver;
    }
    public bool HavegameOver { get => haveGameOver; }
}
public class GameOverController : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;
    public AudioSource typingAudio;
    [SerializeField] private Image BackGroundGameOverTxt;
    [Header("Config")]
    public float typingSpeed = 0.03f;
    public float fadeDuration = 1.5f;
    [Header("Audio Tuning")]
    public float minTimeBetweenSounds = 0.07f; // Tempo mínimo entre um bip e outro
    private float lastSoundTime;
    [SerializeField] private PostsMoneyScriptableObjects _config;
    void Start()
    {
        StartCoroutine(GameOverFlow());
        _config.haveGameOver = true;
        SavegameOver();
    }

    IEnumerator GameOverFlow()
    {
        SetAlpha(1);
        gameOverText.text = "";

        yield return StartCoroutine(TypeText("VOCÊ PERDEU"));

        yield return new WaitForSeconds(1.5f);

        gameOverText.text = "";

        string mensagem =
        "O vírus se espalhou por toda a empresa, causando danos irreparáveis e colocando em risco a segurança dos dados e a reputação da organização.";

        yield return StartCoroutine(TypeText(mensagem));

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(FadeText(1, 0, fadeDuration));

        yield return SceneManager.LoadSceneAsync("Menu");

    }
    IEnumerator TypeText(string text)
    {
        gameOverText.text = "";

        foreach (char c in text)
        {
            gameOverText.text += c;

            if (c != ' ' && typingAudio != null)
            {
                if (Time.time - lastSoundTime >= minTimeBetweenSounds)
                {
                    typingAudio.PlayOneShot(typingAudio.clip);
                    lastSoundTime = Time.time;
                }
            }

            yield return new WaitForSeconds(typingSpeed);
        }
    }
    IEnumerator FadeText(float start, float end, float duration)
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(start, end, t / duration);

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(end);
    }

    void SetAlpha(float a)
    {
        Color c = gameOverText.color;
        c.a = a;
        gameOverText.color = c;

        Color background = BackGroundGameOverTxt.color;
        background.a = a;
        BackGroundGameOverTxt.color = background;
    }
    void SavegameOver()
    {
        HaveGameOver haveGameOver = new HaveGameOver(_config.haveGameOver);
        string json = JsonUtility.ToJson(haveGameOver);
        string path = Application.persistentDataPath + "/gameOver.json";
        File.WriteAllText(path, json);
    }
}
