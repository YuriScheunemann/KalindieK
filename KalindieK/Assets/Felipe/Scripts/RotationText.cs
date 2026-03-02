using UnityEngine;

public class RotationText : MonoBehaviour
{   
    [SerializeField] float velocidade = 50f;
    [SerializeField] float anguloMaximo = 45f;  
    [SerializeField] Vector3 eixoRotacao = Vector3.up;
    
    private Quaternion rotacaoInicial;

    void Start()
    {
        rotacaoInicial = transform.localRotation;
    }

    void Update()
    {
        float angulo = Mathf.PingPong(Time.time * velocidade, anguloMaximo * 2) - anguloMaximo;
        
        transform.localRotation = rotacaoInicial * Quaternion.Euler(eixoRotacao * angulo);
    }
}
