using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CalderoManager : MonoBehaviour
{
    public string[] receta = { "Pocion Roja", "Cristal Azul", "Frasco Verde", "Libro Magico" };

    public GameObject panelInstrucciones;
    public GameObject panelResultado;

    public TMP_Text textoObjetivo;
    public TMP_Text textoTiempo;
    public TMP_Text textoMarcador;
    public TMP_Text textoFeedback;
    public TMP_Text textoResultadoFinal;

    public AudioSource audioSource;
    public AudioClip sonidoAcierto;
    public AudioClip sonidoError;

    private int pasoActual;
    private int aciertos;
    private int errores;
    private float tiempoPartida;
    private bool jugando;

    private void Start()
    {
        jugando = false;
        pasoActual = 0;
        aciertos = 0;
        errores = 0;
        tiempoPartida = 0f;

        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(true);
        }

        if (panelResultado != null)
        {
            panelResultado.SetActive(false);
        }

        if (textoFeedback != null)
        {
            textoFeedback.text = string.Empty;
        }

        ActualizarTiempoUI();
        ActualizarMarcadorUI();
        ActualizarObjetivoUI();
    }

    private void Update()
    {
        if (!jugando) return;

        tiempoPartida += Time.deltaTime;
        ActualizarTiempoUI();
    }

    public void EmpezarJuego()
    {
        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(false);
        }

        if (panelResultado != null)
        {
            panelResultado.SetActive(false);
        }

        jugando = true;
        ActualizarObjetivoUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!jugando) return;

        Ingrediente ing = other.GetComponentInParent<Ingrediente>();
        if (ing == null) return;

        if (pasoActual < receta.Length && ing.nombreIngrediente == receta[pasoActual])
        {
            aciertos++;
            pasoActual++;

            ReproducirSonido(sonidoAcierto);

            if (textoFeedback != null)
            {
                textoFeedback.text = $"¡Correcto! Añadido: {ing.nombreIngrediente}";
            }

            ActualizarMarcadorUI();
            ing.gameObject.SetActive(false);

            if (pasoActual >= receta.Length)
            {
                TerminarJuego();
            }
            else
            {
                ActualizarObjetivoUI();
            }
        }
        else
        {
            errores++;
            ReproducirSonido(sonidoError);

            if (textoFeedback != null)
            {
                string esperado = pasoActual < receta.Length ? receta[pasoActual] : "";
                textoFeedback.text = $"¡Ingrediente incorrecto! Necesitas: {esperado}";
            }

            ActualizarMarcadorUI();
            ing.VolverAlInicio();
        }
    }

    private void TerminarJuego()
    {
        jugando = false;

        int puntuacion = Mathf.Max(10, 100 - errores * 15 - Mathf.RoundToInt(tiempoPartida));
        int recordActual = PlayerPrefs.GetInt("Record_Pociones", 0);

        if (puntuacion > recordActual)
        {
            PlayerPrefs.SetInt("Record_Pociones", puntuacion);
            PlayerPrefs.Save();
        }

        if (panelResultado != null)
        {
            panelResultado.SetActive(true);
        }

        if (textoResultadoFinal != null)
        {
            textoResultadoFinal.text =
                $"Tiempo: {FormatearTiempo(tiempoPartida)}\n" +
                $"Aciertos: {aciertos}\n" +
                $"Errores: {errores}\n" +
                $"Puntuación: {puntuacion}";
        }
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void ActualizarObjetivoUI()
    {
        if (textoObjetivo == null) return;

        if (pasoActual < receta.Length)
        {
            textoObjetivo.text = $"Siguiente: {receta[pasoActual]}";
        }
        else
        {
            textoObjetivo.text = "¡Poción completada!";
        }
    }

    private void ActualizarTiempoUI()
    {
        if (textoTiempo != null)
        {
            textoTiempo.text = FormatearTiempo(tiempoPartida);
        }
    }

    private void ActualizarMarcadorUI()
    {
        if (textoMarcador != null)
        {
            textoMarcador.text = $"Aciertos: {aciertos} | Errores: {errores}";
        }
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private string FormatearTiempo(float segundos)
    {
        int totalSegundos = Mathf.FloorToInt(segundos);
        int minutos = totalSegundos / 60;
        int segs = totalSegundos % 60;
        return $"{minutos:00}:{segs:00}";
    }
}
