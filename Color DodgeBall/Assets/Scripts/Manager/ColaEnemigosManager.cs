using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemyLevelEntry
{
    public GameObject enemyPrefab;
    public int cantidad = 1;
}

[System.Serializable]
public class LevelConfig
{
    public string nombreNivel = "Nivel";
    public List<EnemyLevelEntry> enemigos = new List<EnemyLevelEntry>();
}

public class ColaEnemigosManager : MonoBehaviour
{
    [Header("Puntos de spawn")]
    [SerializeField] private List<Transform> puntosSpawn = new List<Transform>();

    [Header("Puntos objetivo")]
    [SerializeField] private List<Transform> puntosObjetivo = new List<Transform>();

    [Header("Tiempo entre enemigos")]
    [SerializeField] private float tiempoEntreEnemigos = 2f;

    [Header("Nivel actual")]
    [SerializeField] private int nivelActual = 1;

    [Header("Configuracion de niveles")]
    [SerializeField] private List<LevelConfig> niveles = new List<LevelConfig>();

    [Header("Modo de eleccion")]
    [SerializeField] private bool usarSpawnAleatorio = false;
    [SerializeField] private bool usarObjetivoAleatorio = false;

    private ColaEnemigosTDA colaEnemigos;
    private Coroutine rutinaSpawn;
    private TimerManager timer;
    private LevelConfig configuracion;
    private int maxCantidad;
    private int indiceSpawnActual = 0;
    private int indiceObjetivoActual = 0;

    void Start()
    {
        timer = FindAnyObjectByType<TimerManager>();
        CargarNivel(nivelActual);
        rutinaSpawn = StartCoroutine(ProcesarCola());
    }

    public void CargarNivel(int numeroNivel)
    {
        colaEnemigos = null;
        if (niveles == null || niveles.Count == 0)
        {
            Debug.LogWarning("No hay niveles configurados.");
            return;
        }

        if (numeroNivel < 1 || numeroNivel > niveles.Count)
        {
            Debug.LogWarning("El nivel pedido no existe.");
            return;
        }

        configuracion = niveles[numeroNivel - 1];
        if (configuracion == null || configuracion.enemigos == null) return;
        int total = 0;
        maxCantidad = 0;
        foreach (EnemyLevelEntry entry in configuracion.enemigos)
        {
            if (entry == null || entry.enemyPrefab == null || entry.cantidad <= 0) continue;
            total += entry.cantidad;
            maxCantidad = Mathf.Max(maxCantidad, entry.cantidad);
        }

        colaEnemigos = new ColaEnemigosTF();
        colaEnemigos.InicializarCola(total);
        LlenarCola();
    }

    private void LlenarCola()
    {
        // Cada vuelta agrega un enemigo de cada color que todavía tiene cupo.
        for (int vuelta = 0; vuelta < maxCantidad; vuelta++)
        {
            foreach (EnemyLevelEntry entry in configuracion.enemigos)
            {
                if (entry != null && entry.enemyPrefab != null && vuelta < entry.cantidad)
                    colaEnemigos.Acolar(entry.enemyPrefab);
            }
        }
    }


    IEnumerator ProcesarCola()
    {
        var intervalo = new WaitForSeconds(tiempoEntreEnemigos);
        while (colaEnemigos != null && !colaEnemigos.ColaVacia() && (timer == null || !timer.NivelTerminado))
        {
            GameObject enemigoPrefab = colaEnemigos.Primero();
            Transform spawnElegido = ObtenerSpawn();
            Transform objetivoElegido = ObtenerObjetivo();

            if (spawnElegido == null)
            {
                Debug.LogWarning("No hay puntos de spawn cargados.");
                yield break;
            }

            GameObject enemigoInstanciado = Instantiate(enemigoPrefab, spawnElegido.position, Quaternion.identity);

            Enemy enemy = enemigoInstanciado.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.SetTimer(timer);
                if (objetivoElegido != null) enemy.SetTarget(objetivoElegido);
            }

            colaEnemigos.Desacolar();

            yield return intervalo;
            if (colaEnemigos != null && colaEnemigos.ColaVacia() && (timer == null || !timer.NivelTerminado))
                LlenarCola();
        }
    }

    private Transform ObtenerSpawn()
    {
        if (puntosSpawn == null || puntosSpawn.Count == 0)
        {
            return null;
        }

        if (usarSpawnAleatorio)
        {
            int indiceRandom = Random.Range(0, puntosSpawn.Count);
            return puntosSpawn[indiceRandom];
        }

        if (indiceSpawnActual >= puntosSpawn.Count)
        {
            indiceSpawnActual = 0;
        }

        Transform spawn = puntosSpawn[indiceSpawnActual];
        indiceSpawnActual++;

        if (indiceSpawnActual >= puntosSpawn.Count)
        {
            indiceSpawnActual = 0;
        }

        return spawn;
    }

    private Transform ObtenerObjetivo()
    {
        if (puntosObjetivo == null || puntosObjetivo.Count == 0)
        {
            return null;
        }

        if (usarObjetivoAleatorio)
        {
            int indiceRandom = Random.Range(0, puntosObjetivo.Count);
            return puntosObjetivo[indiceRandom];
        }

        if (indiceObjetivoActual >= puntosObjetivo.Count)
        {
            indiceObjetivoActual = 0;
        }

        Transform objetivo = puntosObjetivo[indiceObjetivoActual];
        indiceObjetivoActual++;

        if (indiceObjetivoActual >= puntosObjetivo.Count)
        {
            indiceObjetivoActual = 0;
        }

        return objetivo;
    }

    public void ReiniciarNivel()
    {
        if (rutinaSpawn != null)
        {
            StopCoroutine(rutinaSpawn);
        }

        indiceSpawnActual = 0;
        indiceObjetivoActual = 0;

        CargarNivel(nivelActual);
        rutinaSpawn = StartCoroutine(ProcesarCola());
    }

    public void CambiarNivel(int nuevoNivel)
    {
        nivelActual = nuevoNivel;
        ReiniciarNivel();
    }
}