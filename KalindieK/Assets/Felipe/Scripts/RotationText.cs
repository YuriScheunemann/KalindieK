using UnityEngine;

public class RotationText : MonoBehaviour
{
    [SerializeField] float velocidade = 50f;

    [SerializeField] Vector3 eixoRotacao = Vector3.up;
      void Update()
    {
        transform.Rotate(eixoRotacao * velocidade * Time.deltaTime);
    }
}
