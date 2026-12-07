using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EsferaManager : MonoBehaviour
{
    public GameObject esferaMagica;
    public Transform spawnPoint;

    public GameObject panelInstrucciones;
    public GameObject panelResultado;

    public TMP_Text textoObjetivo;
    public TMP_Text textoTiempo;
    public TMP_Text textoMarcador;
    public TMP_Text textoFeedback;
    public TMP_Text textoResultadoFinal;

    public AudioSource audioSource;
    public AudioClip sonidoMeta;
    public AudioClip sonidoCaida;

    private int caidas;
    private float tiempoPartida;
    private bool jugando;
    private Rigidbody rbEsfera;

    private void Start()
    {
        jugando = false;
        caidas = 0;
        tiempoPartida = 0f;

        if (esferaMagica != null)
        {
            rbEsfera = esferaMagica.GetComponent<Rigidbody>();
            ColocarEnInicio();
            if (rbEsfera != null) rbEsfera.isKinematic = true;
        }

        if (panelInstrucciones != null) panelInstrucciones.SetActive(true);
        if (panelResultado != null) panelResultado.SetActive(false);
        if (textoFeedback != null) textoFeedback.text = string.Empty;
        if (textoObjetivo != null) textoObjetivo.text = "Objetivo: Llega al portal mágico";

        ActualizarTiempoUI();
        ActualizarMarcadorUI();
    }

    private void Update()
    {
        if (!jugando) return;

        tiempoPartida += Time.deltaTime;
        ActualizarTiempoUI();
    }

    public void EmpezarJuego()
    {
        if (panelInstrucciones != null) panelInstrucciones.SetActive(false);
        if (panelResultado != null) panelResultado.SetActive(false);

        if (rbEsfera != null)
        {
            rbEsfera.isKinematic = false;
            rbEsfera.linearVelocity = Vector3.zero;
            rbEsfera.angularVelocity = Vector3.zero;
        }

        jugando = true;
    }

    public void RegistrarCaida()
    {
        if (!jugando) return;

        caidas++;
        ReproducirSonido(sonidoCaida);

        if (textoFeedback != null)
        {
            textoFeedback.text = "¡Has caído en una trampa! Vuelves al inicio";
        }

        ActualizarMarcadorUI();
        ColocarEnInicio();
    }

    public void TerminarJuego()
    {
        if (!jugando) return;

        jugando = false;
        ReproducirSonido(sonidoMeta);

        if (rbEsfera != null)
        {
            rbEsfera.linearVelocity = Vector3.zero;
            rbEsfera.angularVelocity = Vector3.zero;
            rbEsfera.isKinematic = true;
        }

        int puntuacion = Mathf.Max(10, 100 - caidas * 15 - Mathf.RoundToInt(tiempoPartida));
        int recordActual = PlayerPrefs.GetInt("Record_Esfera", 0);

        if (puntuacion > recordActual)
        {
            PlayerPrefs.SetInt("Record_Esfera", puntuacion);
            PlayerPrefs.Save();
        }

        if (panelResultado != null) panelResultado.SetActive(true);

        if (textoResultadoFinal != null)
        {
            textoResultadoFinal.text =
                $"Tiempo: {FormatearTiempo(tiempoPartida)}\n" +
                $"Caídas: {caidas}\n" +
                $"Puntuación: {puntuacion}";
        }
    }

    private void ColocarEnInicio()
    {
        if (esferaMagica != null && spawnPoint != null)
        {
            esferaMagica.transform.position = spawnPoint.position;
        }

        if (rbEsfera != null)
        {
            rbEsfera.linearVelocity = Vector3.zero;
            rbEsfera.angularVelocity = Vector3.zero;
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
            textoMarcador.text = $"Caídas: {caidas}";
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