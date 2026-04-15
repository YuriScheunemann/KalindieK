using UnityEngine;
using System.Collections;

public class MoveWorker : MonoBehaviour
{
    public float passoDistancia = 0.5f;
    public float tempoEntrePassos = 0.3f;

    public Transform pontoA;
    public Transform pontoB;

    private Vector3 destinoAtual;

    void Start()
    {
        destinoAtual = pontoB.position;
        StartCoroutine(Andar());
    }

    IEnumerator Andar()
    {
        while (true)
        {
            // direção até o destino
            Vector3 direcao = (destinoAtual - transform.position).normalized;

            transform.position = Vector3.MoveTowards(transform.position,
                                                        destinoAtual,
                                                        passoDistancia);


            // chegou perto do destino?
            if (Vector3.Distance(transform.position, destinoAtual) < 0.1f)
            {
                // troca destino
                destinoAtual = destinoAtual == pontoA.position ? pontoB.position : pontoA.position;
            }

            yield return new WaitForSeconds(tempoEntrePassos);
        }
    }
}
