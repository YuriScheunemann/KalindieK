using System.Collections;
using TMPro;
using UnityEngine;

public class PatronTimeLeft : MonoBehaviour
{
    [SerializeField] private MissaoNotificacao missaoNotificacao;
    bool _isCoroutineRunning = false;
    [SerializeField] private GameObject painelQuest;
    [SerializeField] private TextMeshProUGUI _timeLeftTxt;
    void Update()
    {
        if (!_isCoroutineRunning && missaoNotificacao.IsQuestAccepted())
        {
            StartCoroutine(timePass());
            _isCoroutineRunning = true;
        }
        if(missaoNotificacao.timeToDo <= 0 && missaoNotificacao.IsQuestAccepted())
        {
            _isCoroutineRunning = false;
            painelQuest.SetActive(false);
            missaoNotificacao.ResetQuest();
        }
    }
    private IEnumerator timePass()
    {
        while (missaoNotificacao.timeToDo > 0)
        {
            missaoNotificacao.timeToDo -= Time.deltaTime;
            _timeLeftTxt.text = missaoNotificacao.timeToDo.ToString("F0") + " tempo para concluir a comissão de patrocínio";
            yield return null;
        }
    }
}
