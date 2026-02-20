using UnityEngine;

public class InteractPC : MonoBehaviour
{
     public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject objetoAtingido = hit.transform.gameObject;

                var renderer = objetoAtingido.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.material.color = Color.red;
                }

            }
        }
    }
}