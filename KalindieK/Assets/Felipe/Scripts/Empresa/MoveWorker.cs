using UnityEngine;
using System.Collections;
public class MoveWorker : MonoBehaviour
{
    public float passoDistancia = 0.5f;
    public float tempoEntrePassos = 0.3f;

    void Start()
    {
        StartCoroutine(Andar());
    }

    IEnumerator Andar()
    {
        while(true)
        {
            transform.position += Vector3.right * passoDistancia;
            yield return new WaitForSeconds(tempoEntrePassos);
        }
    }
}
