using UnityEngine;

public class ZoomMouse : MonoBehaviour
{
    public float scrollSpeed = 10f;
    public float minY = 0f;
    public float maxY = 20f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            Vector3 pos = transform.position;
            pos.y += scroll * scrollSpeed;
            pos.y = Mathf.Clamp(pos.y, minY, maxY);

            transform.position = pos;
        }
    }
}
