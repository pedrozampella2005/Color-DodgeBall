using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class ResultadosSesionUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI abbText;
    [SerializeField] private TextMeshProUGUI quickSortText;
    [SerializeField, Min(1)] private int cantidadMaxima = 5;

    private void Start()
    {
        if (abbText != null)
        {
            var tiempos = new List<ResultadoNivel>();
            GameFlowData.arbolTiempos.RecorridoInOrder(tiempos);
            Mostrar(abbText, tiempos, true);
        }
        if (quickSortText != null)
        {
            var puntajes = GameFlowData.resultadosSesion.ToArray();
            QuickSortResultados.OrdenarPorPuntajeDesc(puntajes);
            Mostrar(quickSortText, puntajes, false);
        }
    }

    private void Mostrar(TextMeshProUGUI columna, IList<ResultadoNivel> resultados, bool porTiempo)
    {
        var texto = new StringBuilder(porTiempo ? "TIEMPOS" : "PUNTAJES");
        if (resultados.Count == 0)
            texto.Append("\nSin resultados.");

        int limite = Mathf.Min(cantidadMaxima, resultados.Count);
        for (int i = 0; i < limite; i++)
        {
            var resultado = resultados[i];
            texto.Append('\n').Append(i + 1).Append(". ").Append(resultado.nombreJugador).Append("   ");
            if (porTiempo)
                texto.Append(resultado.tiempoCompletado.ToString("F1")).Append(" s");
            else
                texto.Append(resultado.puntaje).Append(" pts");
        }
        columna.richText = false;
        columna.text = texto.ToString();
    }
}
