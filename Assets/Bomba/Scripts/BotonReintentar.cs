using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonReintentar : MonoBehaviour
{
    public void Reiniciar()
    {
        Debug.Log("CLICK Reiniciar ✅");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
