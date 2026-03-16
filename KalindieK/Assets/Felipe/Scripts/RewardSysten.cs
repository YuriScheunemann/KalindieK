using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;
using System.Runtime.CompilerServices;

public class RewardSysten : MonoBehaviour
{
    [Header("Referencias de UI")]
    [Space(10)]
    public GameObject rewardPanel;// painel/canvas que vai aparecer
    public TextMeshProUGUI rewardText; //texto do prompt
    public Button acceptButton; // botao para aceitar   

    [Header("Settings")]
    [Space(10)]
    public float timeBetweenRewards = 30f; // 30 segundos

    private bool isWaiting;

        
    


    void Start()
    {
        // garante que o painel comece escondido
        rewardPanel.SetActive(false);
        //configura o clique do botao via codigo
        acceptButton.onClick.AddListener(ClaimReward);

        //inicia a rotina de tempo
        StartCoroutine(RewardTimerRoutine());

    }

    IEnumerator RewardTimerRoutine()
    {
        while (true)
        {
            //espera 30 seg
            yield return new WaitForSeconds(timeBetweenRewards);

            //quando o tempo bate, mostra o painel
            ShowRewardPanel();
        }
    }

    void ShowRewardPanel()
    {
        rewardText.text = "pegue sua recompensa!";
        rewardPanel.SetActive(true);
        //SE QUISER TIRAR PAUSA O JOGO ENQUANTO O PAINEL APARECE
        //Time.timeScale = 0f;
    }

  public void ClaimReward()
    {
        //Acao de recompensa
        Debug.Log("Recompensa aceita");
        //Money.

        //esconde o painel
        rewardPanel.SetActive(false);
        //Time.timeScale = 1f; //retorna o tempo do jogo
    }
}
