using UnityEngine;
using TMPro;  

public class TextFade : MonoBehaviour
{
    public TextMeshProUGUI meuTexto;
    public float velocidade = 1f;

    void Update()
    {
        float pingPong = Mathf.PingPong(Time.time * velocidade, 1f);
        
        float alphaSuave = Mathf.SmoothStep(0f, 1f, pingPong);

        Color cor = meuTexto.color;
        cor.a = alphaSuave;
        meuTexto.color = cor;
    }
}
