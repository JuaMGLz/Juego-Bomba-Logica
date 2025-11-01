using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class UdpHandReceiver : MonoBehaviour
{
    [Header("Network")]
    public int port = 9000;

    [Header("Output (normalized 0..1)")]
    [Range(0f,1f)] public float xNorm = 0.5f;
    [Range(0f,1f)] public float yNorm = 0.5f;
    public bool down;

    UdpClient udp;
    Thread recvThread;
    volatile bool running = false;

    void Start()
    {
        udp = new UdpClient(port);
        running = true;
        recvThread = new Thread(ReceiveLoop);
        recvThread.IsBackground = true;
        recvThread.Start();
        DontDestroyOnLoad(gameObject);
    }

    void ReceiveLoop()
    {
        IPEndPoint any = new IPEndPoint(IPAddress.Any, port);
        while (running)
        {
            try
            {
                byte[] data = udp.Receive(ref any);
                string s = Encoding.UTF8.GetString(data);
                // Formato: "x y down" (x,y en 0..1)
                var parts = s.Split(' ');
                if (parts.Length >= 3)
                {
                    if (float.TryParse(parts[0], out float x) &&
                        float.TryParse(parts[1], out float y) &&
                        int.TryParse(parts[2], out int d))
                    {
                        xNorm = Mathf.Clamp01(x);
                        // Invertimos Y para coord de pantalla (opcional)
                        yNorm = Mathf.Clamp01(1f - y);
                        down = (d == 1);
                    }
                }
            }
            catch { /* Ignorar errores esporádicos */ }
        }
    }

    void OnDestroy()
    {
        running = false;
        try { udp?.Close(); } catch {}
        try { recvThread?.Interrupt(); } catch {}
    }
}
