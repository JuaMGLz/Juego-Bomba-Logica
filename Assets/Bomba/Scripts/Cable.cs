using UnityEngine;

public class Cable : MonoBehaviour
{
    public bool esCorrecto = false;

    public void OnHandDown()
    {
        Juego.Instance?.OnCableCut(this);
    }
}
