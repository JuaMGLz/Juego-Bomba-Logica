using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CursorInteractor2D : MonoBehaviour
{
    public UdpHandReceiver receiver;
    public Camera cam;
    public float zWorld = 0f; // plano 2D

    void Reset()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (receiver == null) return;
        if (cam == null) cam = Camera.main;
        Vector3 screen = new Vector3(receiver.xNorm * Screen.width, receiver.yNorm * Screen.height, 0f);
        Vector3 world = cam.ScreenToWorldPoint(screen);
        world.z = zWorld;
        transform.position = world;

        if (receiver.down)
        {
            var hit = Physics2D.OverlapPoint(world);
            if (hit) hit.SendMessage("OnHandDown", SendMessageOptions.DontRequireReceiver);
        }
    }
}
