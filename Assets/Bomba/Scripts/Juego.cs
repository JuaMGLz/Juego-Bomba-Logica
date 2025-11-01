using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Juego : MonoBehaviour
{
    public static Juego Instance;

    public enum Estado { ARMED, DISARMED, EXPLODED }
    public Estado estado = Estado.ARMED;

    [Header("UI")]
    public Text timerText;
    public float tiempo = 30f;

    [Header("FX")]
    public Animator bombaAnimator; // opcional
    public AudioSource fxCorte;
    public AudioSource fxError;
    public AudioSource fxBoom;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (estado != Estado.ARMED) return;
        tiempo -= Time.deltaTime;
        if (timerText) timerText.text = Mathf.CeilToInt(tiempo).ToString();
        if (tiempo <= 0f) Explotar();
    }

    public void OnCableCut(Cable cable)
    {
        if (estado != Estado.ARMED) return;
        if (cable.esCorrecto) Desarmar();
        else Explotar();
    }

    public void Desarmar()
    {
        estado = Estado.DISARMED;
        if (fxCorte) fxCorte.Play();
        if (bombaAnimator) bombaAnimator.SetTrigger("safe");
        StartCoroutine(Reiniciar(2f));
    }

    public void Explotar()
    {
        if (estado != Estado.ARMED) return;
        estado = Estado.EXPLODED;
        if (fxBoom) fxBoom.Play();
        if (bombaAnimator) bombaAnimator.SetTrigger("boom");
        StartCoroutine(Reiniciar(2.5f));
    }

    IEnumerator Reiniciar(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
