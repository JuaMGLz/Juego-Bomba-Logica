using UnityEngine;
using TMPro;

public class Contador : MonoBehaviour
{
    [Header("Tiempo")]
    public float ContadorTiempo = 5f;

    [Header("VFX/UI")]
    public GameObject Explosion;
    public GameObject GameOverPanel;   // Derrota
    public GameObject WinPanel;        // Opcional: Victoria
    public TextMeshProUGUI TimerText;

    private bool terminado;

    void Awake()
    {
        if (ContadorTiempo <= 0f) ContadorTiempo = 30f;
        if (GameOverPanel) GameOverPanel.SetActive(false);
        if (WinPanel) WinPanel.SetActive(false);
    }

    void Update()
    {
        if (terminado) return;

        ContadorTiempo -= Time.deltaTime;
        if (TimerText != null)
            TimerText.text = $"Tiempo: {Mathf.CeilToInt(Mathf.Max(0f, ContadorTiempo))}s";

        if (ContadorTiempo <= 0f)
            ExplotarAhora();
    }

    // --- Métodos nuevos para integrarse con los cables ---

    // Llamar cuando el jugador corta los 3 cables en el orden correcto
    public void DesactivarBomba()
    {
        if (terminado) return;
        terminado = true;

        if (TimerText) TimerText.text = "DESACTIVADA";
        if (WinPanel) WinPanel.SetActive(true);

        // NO destruimos el objeto ni instanciamos explosión.
        // Deshabilitamos este script para congelar el tiempo.
        enabled = false;
    }

    /* Llamar cuando se equivoca de orden (si quieres castigar)
    public void PenalizarTiempo(float segundos)
    {
        if (terminado) return;
        ContadorTiempo = Mathf.Max(0f, ContadorTiempo - Mathf.Abs(segundos));
        // Si el tiempo llegó a cero por la penalización, explota:
        if (ContadorTiempo <= 0f) ExplotarAhora();
    }*/

    // --- Lo que ya hacía tu script (con nombre más claro) ---
    public void ExplotarAhora()
    {
        if (terminado) return;
        terminado = true;

        if (Explosion)
            Instantiate(Explosion, transform.position, transform.rotation);

        if (GameOverPanel)
            GameOverPanel.SetActive(true);

        // Si quieres que la dinamita no desaparezca, comenta la línea de abajo.
        Destroy(gameObject);
    }
}

