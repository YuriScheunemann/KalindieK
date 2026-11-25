using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndGameQuest : MonoBehaviour
{
    [Header("Requisitos")]
    public int postsNecessarios = 10;
    public float dinheiroNecessario = 1500f;
    public int empregadosNecessarios = 15;

    [Header("Refer�ncias")]
    public Empregado empregado;
    public MoneyManager moneyManager;
    [SerializeField] private PostsMoneyScriptableObjects scriptableObjects;
    public Button botaoFinal;

    [Header("Textos de Progresso")]
    public TextMeshProUGUI textoDinheiro;
    public TextMeshProUGUI textoEmpregados;
    public TextMeshProUGUI textoPosts;

    [Header("Cores")]
    public Color corIncompleto = Color.white;
    public Color corCompleto = Color.green;

    [Header("Cena")]
    public string nomeCenaCutscene = "Cutscene";

    private bool liberado = false;

    void Start()
    {
        if (botaoFinal != null)
        {
            botaoFinal.gameObject.SetActive(false);
            botaoFinal.onClick.AddListener(IrParaCutscene);
        }
    }

    void Update()
    {
        // valores atuais
        float dinheiroAtual = (moneyManager != null && moneyManager.moneyData != null)
        ? moneyManager.moneyData.moneyAtualizated : 0f;

        int empregadosAtual = empregado != null
            ? empregado.totalEmployees : 0;

        int postsAtual = GameController.Instance != null
            ? GameController.Instance.postCount : 0;

        AtualizarTexto(textoDinheiro, "Dinheiro",
            $"${dinheiroAtual:F0}/{dinheiroNecessario:F0}",
            dinheiroAtual >= dinheiroNecessario);

        AtualizarTexto(textoEmpregados, "Empregados",
            $"{empregadosAtual}/{empregadosNecessarios}",
            empregadosAtual >= empregadosNecessarios);

        AtualizarTexto(textoPosts, "Posts",
            $"{postsAtual}/{postsNecessarios}",
            postsAtual >= postsNecessarios);

        // libera o bot�o
        if (liberado) return;

        if (dinheiroAtual >= dinheiroNecessario &&
            empregadosAtual >= empregadosNecessarios &&
            postsAtual >= postsNecessarios)
        {
            liberado = true; // trava: o bot�o n�o some se o player gastar dinheiro depois

            if (botaoFinal != null)
                botaoFinal.gameObject.SetActive(true);

            Debug.Log("Condi��es do final cumpridas!");
        }
    }

    void AtualizarTexto(TextMeshProUGUI texto, string titulo, string valor, bool completo)
    {
        if (texto == null) return;

        texto.text = $"{titulo}: {valor}";
        texto.color = completo ? corCompleto : corIncompleto;
    }

    void IrParaCutscene()
    {
        SceneManager.LoadScene(nomeCenaCutscene);
    }
}