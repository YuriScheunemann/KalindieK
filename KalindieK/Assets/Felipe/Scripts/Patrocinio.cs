using UnityEngine;
using TMPro;
using System.Collections;

public class Patrocinio : MonoBehaviour
{
    public enum TipoPatrocinio
    {
        Ruim,
        Medio,
        Hard
    }

    [Header("Referências")]
    public PostsMoneyScriptableObjects moneySO;
    public Empregado empregado;

    [Header("UI")]
    public GameObject painelPatrocinio;
    public TextMeshProUGUI textoPatrocinio;

    private TipoPatrocinio tipoAtual;
    private float recompensaAtual;
    private bool ativo = false;

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
    {
        Debug.Log("ENTER DETECTADO");

        if (painelPatrocinio.activeSelf)
        {
            AceitarPatrocinio();
        }
    }
}


    public void TentarPatrocinio()
    {
        if (ativo) return;

        float chance = Random.value;

        if (chance < 0.3f)
        {
            GerarPatrocinio();
        }
    }

    void GerarPatrocinio()
    {
        ativo = true;

        float rand = Random.value;

        if (rand < 0.5f)
        {
            tipoAtual = TipoPatrocinio.Ruim;
            recompensaAtual = 50f;
        }
        else if (rand < 0.8f)
        {
            tipoAtual = TipoPatrocinio.Medio;
            recompensaAtual = 75f;
        }
        else
        {
            tipoAtual = TipoPatrocinio.Hard;
            recompensaAtual = 100f;
        }

        textoPatrocinio.text =
            "Patrocínio " + tipoAtual +
            "\nRecompensa: $" + recompensaAtual +
            "\nDuração: 60s";

        painelPatrocinio.SetActive(true);
    }

    public void AceitarPatrocinio()
    {
        if (!empregado.TryUseEmployee())
        {
            textoPatrocinio.text = "Sem empregados livres!";
            return;
        }

        StartCoroutine(PatrocinioRoutine());
    }

    IEnumerator PatrocinioRoutine()
    {
        painelPatrocinio.SetActive(false);

        Debug.Log("Patrocínio iniciado...");

        yield return new WaitForSeconds(60f);

        moneySO.moneyAtualizated += recompensaAtual;

        Debug.Log("Ganhou: $" + recompensaAtual);

        empregado.ReleaseEmployee();

        ativo = false;
    }
}
