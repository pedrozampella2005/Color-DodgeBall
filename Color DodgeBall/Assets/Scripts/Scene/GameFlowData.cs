using System.Collections.Generic;
using UnityEngine;

public static class GameFlowData
{
    public static string lastLevelSceneName = "";
    public static string nombreJugadorActual = "Jugador";
    public static List<ResultadoNivel> resultadosSesion = new List<ResultadoNivel>();
    public static ArbolTiemposABB arbolTiempos = new ArbolTiemposABB();

    private struct Totales
    {
        public float tiempoUsado;
        public float tiempoRestante;
        public int bajas;
        public int puntos;
    }

    private static Totales partida;
    private static Totales alEntrarAlNivel;
    private static bool nivelRegistrado;
    private static bool resultadoRegistrado;

    public static void SetNombreJugador(string nombre)
    {
        nombreJugadorActual = string.IsNullOrWhiteSpace(nombre) ? "Jugador" : nombre.Trim();
    }

    public static void ResetSession()
    {
        lastLevelSceneName = "";
        partida = default;
        alEntrarAlNivel = default;
        nivelRegistrado = false;
        resultadoRegistrado = false;
    }

    public static void IniciarNivel(string nombreEscena)
    {
        // Repetir un nivel recupera lo ganado antes de entrar a esa cancha.
        if (lastLevelSceneName == nombreEscena)
            partida = alEntrarAlNivel;
        else
            alEntrarAlNivel = partida;

        lastLevelSceneName = nombreEscena;
        nivelRegistrado = false;
        resultadoRegistrado = false;
    }

    public static void RegistrarNivelCompletado(float tiempoUsado, float tiempoRestante, int enemigosEliminados)
    {
        if (nivelRegistrado) return;
        nivelRegistrado = true;
        partida.tiempoUsado += tiempoUsado;
        partida.tiempoRestante += tiempoRestante;
        partida.bajas += enemigosEliminados;
        partida.puntos += enemigosEliminados * 100 + Mathf.RoundToInt(tiempoRestante);
    }

    public static void RegistrarResultadoFinal(int nivel, string nombreEscena)
    {
        if (!nivelRegistrado || resultadoRegistrado) return;
        resultadoRegistrado = true;
        var resultado = new ResultadoNivel(nombreJugadorActual, nivel, nombreEscena,
            partida.tiempoUsado, partida.tiempoRestante, partida.bajas, partida.puntos);
        resultadosSesion.Add(resultado);
        arbolTiempos.Agregar(resultado);
    }

    public static void BorrarRanking()
    {
        resultadosSesion.Clear();
        arbolTiempos.InicializarArbol();
        ResetSession();
    }
}
