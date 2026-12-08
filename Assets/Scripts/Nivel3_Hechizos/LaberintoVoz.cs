using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LaberintoVoz : MonoBehaviour, ISpeechToTextListener
{
    public Transform jugador;
    public Transform meta;
    public TMP_Text texto;
    public LayerMask obstaculos;
    public int columnas = 8;
    public int filas = 8;
    public float velocidad = 3f;

    // UI y navegación del proyecto.
    public GameObject panelInstrucciones;
    public GameObject panelResultado;
    public TMP_Text txtTiempo;
    public TMP_Text txtResultadoTiempo;
    public TMP_Text txtResultadoPuntos;
    public TMP_Text txtResultadoRecord;
    public string nombreEscenaMenu = "MenuPrincipal";

    // Guardamos las instrucciones reconocidas en un array.
    public string[] instrucciones = new string[0];

    private bool jugando;
    private bool ejecutando;
    private bool bloqueado;
    private bool terminado;
    private float tiempo;
    private int choques;

    void Start()
    {
        SpeechToText.Initialize("es-ES");
        texto.text = "Pulsa ESCUCHAR";
        panelInstrucciones.SetActive(true);
        panelResultado.SetActive(false);
    }

    void Update()
    {
        if (!jugando || terminado)
            return;

        tiempo += Time.deltaTime;
        txtTiempo.text = "Tiempo: " + tiempo.ToString("F1") + " s";
    }

    // Se llama desde el botón EMPEZAR.
    public void EmpezarPartida()
    {
        jugando = true;
        tiempo = 0f;
        choques = 0;
        panelInstrucciones.SetActive(false);
        panelResultado.SetActive(false);
        texto.text = "Pulsa ESCUCHAR";
    }

    // Se llama desde el botón ESCUCHAR.
    public void Escuchar()
    {
        if (!jugando || ejecutando || terminado || SpeechToText.IsBusy())
            return;

        if (!SpeechToText.IsServiceAvailable())
        {
            texto.text = "Voz no disponible";
            return;
        }

        SpeechToText.RequestPermissionAsync(permiso =>
        {
            if (permiso == SpeechToText.Permission.Granted)
            {
                if (!SpeechToText.Start(this))
                    texto.text = "No se pudo iniciar el micrófono";
            }
            else
                texto.text = "Permiso de micrófono denegado";
        });
    }

    // Recibimos una instrucción completa cada vez.
    public void OnResultReceived(string frase, int? error)
    {
        if (error.HasValue || string.IsNullOrWhiteSpace(frase))
        {
            texto.text = "No se reconoció la voz";
            return;
        }

        Debug.Log("Voz reconocida: [" + frase + "]");

        string orden = frase.ToLowerInvariant().Trim().TrimEnd('.', '!', '?', ',', ' ');
        string[] partes = orden.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (partes.Length >= 2 &&
            (partes[0] == "avanza" || partes[0] == "retrocede"))
        {
            int casillas = ObtenerNumero(partes[1]);
            bool formatoCorrecto = partes.Length == 2 ||
                (partes.Length == 3 &&
                 (partes[2] == "casilla" || partes[2] == "casillas"));

            if (casillas > 0 && formatoCorrecto)
                orden = partes[0].ToUpperInvariant() + " " + casillas;
            else
            {
                texto.text = "Orden no válida: " + frase;
                return;
            }
        }
        else if (orden == "gira izquierda" || orden == "gira a la izquierda")
            orden = "IZQUIERDA";
        else if (orden == "gira derecha" || orden == "gira a la derecha")
            orden = "DERECHA";
        else if (orden == "da la vuelta")
            orden = "VUELTA";
        else
        {
            texto.text = "Orden no válida: " + frase;
            return;
        }

        Array.Resize(ref instrucciones, instrucciones.Length + 1);
        instrucciones[instrucciones.Length - 1] = orden;

        texto.text = "Órdenes: " + string.Join(" - ", instrucciones);
    }

    // El reconocedor puede devolver cifras ("5") o palabras ("cinco").
    private int ObtenerNumero(string palabra)
    {
        if (int.TryParse(palabra, out int numero))
            return numero;

        switch (palabra)
        {
            case "uno":
            case "un":
            case "una": return 1;
            case "dos": return 2;
            case "tres": return 3;
            case "cuatro": return 4;
            case "cinco": return 5;
            case "seis": return 6;
            case "siete": return 7;
            case "ocho": return 8;
            case "nueve": return 9;
            case "diez": return 10;
            case "once": return 11;
            case "doce": return 12;
            case "trece": return 13;
            case "catorce": return 14;
            case "quince": return 15;
            case "dieciséis":
            case "dieciseis": return 16;
            case "diecisiete": return 17;
            case "dieciocho": return 18;
            case "diecinueve": return 19;
            case "veinte": return 20;
            default: return -1;
        }
    }

    // Se llama desde el botón EJECUTAR.
    public void Ejecutar()
    {
        if (!jugando || ejecutando || terminado || SpeechToText.IsBusy() || instrucciones.Length == 0)
            return;

        StartCoroutine(Recorrer());
    }

    private IEnumerator Recorrer()
    {
        ejecutando = true;
        bloqueado = false;

        foreach (string ordenOriginal in instrucciones)
        {
            if (string.IsNullOrWhiteSpace(ordenOriginal))
                continue;

            string orden = ordenOriginal.Trim().ToUpperInvariant();
            texto.text = "Ejecutando: " + orden;

            string[] partes = orden.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (partes[0] == "AVANZA" && partes.Length >= 2 && int.TryParse(partes[1], out int pasosAvanza))
                yield return Mover(1, pasosAvanza);
            else if (partes[0] == "RETROCEDE" && partes.Length >= 2 && int.TryParse(partes[1], out int pasosRetrocede))
                yield return Mover(-1, pasosRetrocede);
            else if (orden == "IZQUIERDA")
                jugador.Rotate(0f, -90f, 0f, Space.World);
            else if (orden == "DERECHA")
                jugador.Rotate(0f, 90f, 0f, Space.World);
            else if (orden == "VUELTA")
                jugador.Rotate(0f, 180f, 0f, Space.World);

            if (bloqueado || terminado)
                break;
        }

        instrucciones = new string[0];

        if (terminado)
        {
            texto.text = "¡META CONSEGUIDA!";
            FinalizarPartida();
        }
        else if (bloqueado)
            texto.text = "Obstáculo o borde del tablero";
        else
            texto.text = "Recorrido terminado";

        ejecutando = false;
    }

    // Mueve el personaje tantas casillas como indique la orden.
    private IEnumerator Mover(int sentido, int casillas)
    {
        for (int i = 0; i < casillas; i++)
        {
            Vector3 direccion = jugador.forward * sentido;

            Vector3 destino = new Vector3(
                Mathf.RoundToInt(jugador.position.x + direccion.x),
                jugador.position.y,
                Mathf.RoundToInt(jugador.position.z + direccion.z));

            bool fuera = destino.x < 0 || destino.x >= columnas ||
                         destino.z < 0 || destino.z >= filas;

            bool hayObstaculo = Physics.CheckBox(
                destino + Vector3.up * 0.5f,
                new Vector3(0.4f, 0.45f, 0.4f),
                Quaternion.identity, obstaculos);

            if (fuera || hayObstaculo)
            {
                Debug.Log($"Bloqueado en {destino} | Fuera: {fuera} | Obstáculo: {hayObstaculo}");
                choques++;
                bloqueado = true;
                yield break;
            }

            while (Vector3.Distance(jugador.position, destino) > 0.01f)
            {
                jugador.position = Vector3.MoveTowards(
                    jugador.position, destino, velocidad * Time.deltaTime);
                yield return null;
            }

            jugador.position = destino;

            if (meta != null &&
                Mathf.Abs(jugador.position.x - meta.position.x) < 0.1f &&
                Mathf.Abs(jugador.position.z - meta.position.z) < 0.1f)
            {
                terminado = true;
                yield break;
            }
        }
    }

    private void FinalizarPartida()
    {
        jugando = false;

        int puntos = 1000 - Mathf.RoundToInt(tiempo * 10f) - (choques * 25);
        if (puntos < 100)
            puntos = 100;

        int record = PlayerPrefs.GetInt("Record_Hechizos", 0);
        if (puntos > record)
        {
            record = puntos;
            PlayerPrefs.SetInt("Record_Hechizos", record);
            PlayerPrefs.Save();
        }

        txtResultadoTiempo.text = "Tiempo: " + tiempo.ToString("F1") + " s (Choques: " + choques + ")";
        txtResultadoPuntos.text = "Puntos: " + puntos;
        txtResultadoRecord.text = "Récord: " + record;
        panelResultado.SetActive(true);
    }

    public void Reintentar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    // Métodos obligatorios del plugin de voz.
    public void OnReadyForSpeech() { texto.text = "Escuchando..."; }
    public void OnBeginningOfSpeech() { }
    public void OnVoiceLevelChanged(float nivel) { }
    public void OnPartialResultReceived(string frase) { }
}