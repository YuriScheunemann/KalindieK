using UnityEngine;

public class DialogueProgress : MonoBehaviour
{
    public static DialogueProgress Instance;

    private const string CHAVE = "DialogueAtual";
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public int GetDialogoAtual()
    {
        return PlayerPrefs.GetInt(CHAVE, 0);
    }

    public void ProximoDialogo()
    {
        int atual = GetDialogoAtual();

        PlayerPrefs.SetInt(CHAVE, atual + 1);
        PlayerPrefs.Save();
    }

    public void Resetar()
    {
        PlayerPrefs.DeleteKey(CHAVE);
        PlayerPrefs.Save();
    }
}