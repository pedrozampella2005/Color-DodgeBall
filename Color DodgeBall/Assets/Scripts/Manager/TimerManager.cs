using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    [Header("Tiempo y objetivo")]
    [SerializeField, Min(0)] private float time = 60f;
    [SerializeField, Min(1)] private int requiredKills = 5;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI killsText;
    [SerializeField] private string defeatSceneName = "Defeat";
    [SerializeField] private string victorySceneName = "Victory";
    [SerializeField] private string finalLevelName = "Level 2";

    private double limite;
    private int segundosVisibles = -1;
    private int currentKills;
    private bool gameFinished;
    public bool NivelTerminado => gameFinished;

    private void Start()
    {
        GameFlowData.IniciarNivel(SceneManager.GetActiveScene().name);
        limite = Time.timeAsDouble + time;
        ActualizarReloj(time);
        ActualizarBajas();
    }

    private void Update()
    {
        if (gameFinished) return;
        float restante = (float)(limite - Time.timeAsDouble);
        ActualizarReloj(restante);
        if (restante <= 0f)
            PerderNivel();
    }

    public void RegisterKill()
    {
        if (gameFinished || Time.timeScale <= 0f) return;
        float restante = (float)(limite - Time.timeAsDouble);
        if (restante <= 0f)
        {
            PerderNivel();
            return;
        }

        currentKills++;
        ActualizarBajas();
        if (currentKills < requiredKills) return;

        gameFinished = true;
        var escena = SceneManager.GetActiveScene();
        GameFlowData.RegistrarNivelCompletado(time - restante, restante, currentKills);
        int siguiente = escena.buildIndex + 1;
        if (escena.name == finalLevelName || siguiente >= SceneManager.sceneCountInBuildSettings)
        {
            string digitos = System.Text.RegularExpressions.Regex.Match(escena.name, @"\d+").Value;
            int nivel = int.TryParse(digitos, out int numero) ? numero : -1;
            GameFlowData.RegistrarResultadoFinal(nivel, escena.name);
            SceneManager.LoadScene(victorySceneName);
            return;
        }

        SceneManager.LoadScene(siguiente);
    }

    private void PerderNivel()
    {
        gameFinished = true;
        SceneManager.LoadScene(defeatSceneName);
    }

    private void ActualizarReloj(float restante)
    {
        int segundos = Mathf.Max(0, Mathf.CeilToInt(restante));
        if (segundos == segundosVisibles) return;
        segundosVisibles = segundos;
        if (timerText == null) return;
        timerText.SetText("{0} s", segundos);
        timerText.color = segundos <= 20 ? Color.red : Color.white;
    }

    private void ActualizarBajas()
    {
        if (killsText != null)
            killsText.SetText("Bajas  {0} / {1}", currentKills, requiredKills);
    }
}
