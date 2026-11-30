using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickDebug : MonoBehaviour
{
    [SerializeField] private AudioSource listener;
    [SerializeField] private AudioClip clickSound;
    private void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;
        listener.PlayOneShot(clickSound);
      
        if (EventSystem.current == null)
        {
            //Debug.LogError("CLICKDEBUG: não existe EventSystem na cena!");
            return;
        }

        PointerEventData dados = new PointerEventData(EventSystem.current);
        dados.position = Input.mousePosition;

        List<RaycastResult> resultados = new List<RaycastResult>();
        EventSystem.current.RaycastAll(dados, resultados);

      //  Debug.Log("CLICKDEBUG: cursor=" + Cursor.lockState + " | objetos sob o mouse: " + resultados.Count);

       /* for (int i = 0; i < resultados.Count; i++)
            Debug.Log("CLICKDEBUG [" + i + "] " + resultados[i].gameObject.name);*/
    }
}