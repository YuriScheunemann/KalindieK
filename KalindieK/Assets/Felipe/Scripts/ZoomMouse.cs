using UnityEngine;
using UnityEngine.UI;

public class ZoomMouse : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float scrollSpeed = 0.5f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if(scroll != 0)
        {
            scrollRect.verticalNormalizedPosition += scroll * scrollSpeed;
        }
    }
}
