using UnityEngine;

public interface ColaEnemigosTDA
{
    void InicializarCola(int capacidad);
    void Acolar(GameObject x);
    void Desacolar();
    bool ColaVacia();
    GameObject Primero();
    int Cantidad();
}

public class ColaEnemigosTF : ColaEnemigosTDA
{
    private GameObject[] elementos;
    private int frente;
    private int cantidad;

    public void InicializarCola(int capacidad)
    {
        elementos = new GameObject[Mathf.Max(1, capacidad)];
        frente = 0;
        cantidad = 0;
    }

    public void Acolar(GameObject x)
    {
        if (elementos == null || cantidad == elementos.Length)
        {
            Debug.LogWarning("La cola de enemigos no tiene espacio.");
            return;
        }

        // El arreglo circular reutiliza las posiciones liberadas al desacolar.
        elementos[(frente + cantidad) % elementos.Length] = x;
        cantidad++;
    }

    public void Desacolar()
    {
        if (ColaVacia()) return;
        elementos[frente] = null;
        frente = (frente + 1) % elementos.Length;
        cantidad--;
    }

    public bool ColaVacia() => cantidad == 0;
    public GameObject Primero() => ColaVacia() ? null : elementos[frente];
    public int Cantidad() => cantidad;
}
