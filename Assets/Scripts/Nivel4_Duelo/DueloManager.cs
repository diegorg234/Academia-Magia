using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;

public class DueloManager : MonoBehaviour
{
    public Gestos scriptGestos;
    public Animator animatorMago;
    public Animator animatorEnemigo;

    public GameObject panelInstrucciones;
    public GameObject panelResultado;

    public TMP_Text textoRonda;
    public TMP_Text textoGestoPedido;
    public TMP_Text textoTiempoRonda;
    public TMP_Text textoMarcador;
    public TMP_Text textoFeedback;
    public TMP_Text textoResultadoFinal;

    public int totalRondas = 6;
    public int segundosPorRonda = 6;
    public float tiempoMantenerGesto = 0.4f;
    public float tiempoEntreRondas = 4.5f;

    private int rondaActual = 0;
    private int aciertos = 0;
    private int fallos = 0;
    private int puntuacion = 0;
    private int segundosRestantes = 0;

    private string gestoPedido = "";
    private float contadorUnSegundo = 0f;
    private float contadorMantener = 0f;
    private float contadorEspera = 0f;
    private float retrasoDanoEnemigo = 0f;
    private bool danoEnemigoPendiente = false;
    private float retrasoAtaqueEnemigo = 0f;
    private bool ataqueEnemigoPendiente = false;

    private bool jugando = false;
    private bool esperandoSiguiente = false;

    void Start()
    {
        panelInstrucciones.SetActive(true);
        panelResultado.SetActive(false);
    }

    public void EmpezarJuego()
    {
        aciertos = 0;
        fallos = 0;
        puntuacion = 0;
        rondaActual = 0;
        jugando = true;
        esperandoSiguiente = false;

        panelInstrucciones.SetActive(false);
        panelResultado.SetActive(false);

        ActualizarMarcador();
        SiguienteRonda();
    }

    void SiguienteRonda()
    {
        rondaActual++;

        if (rondaActual > totalRondas)
        {
            TerminarDuelo();
            return;
        }

        int aleatorio = Random.Range(0, 3);
        if (aleatorio == 0)
        {
            gestoPedido = "ManoAbierta";
            textoGestoPedido.text = "¡Defiéndete!\nHaz: MANO ABIERTA";
        }
        else if (aleatorio == 1)
        {
            gestoPedido = "PunoCerrado";
            textoGestoPedido.text = "¡Ataca!\nHaz: PUÑO CERRADO";
        }
        else
        {
            gestoPedido = "PulgarArriba";
            textoGestoPedido.text = "¡Contrahechizo!\nHaz: PULGAR ARRIBA";
        }

        textoRonda.text = "Ronda " + rondaActual + "/" + totalRondas;
        if(rondaActual != 1)
            textoFeedback.text = "SIGUIENTE RONDA";

        segundosRestantes = segundosPorRonda;
        contadorUnSegundo = 0f;
        textoTiempoRonda.text = "Tiempo: " + segundosRestantes + "s";

        contadorMantener = 0f;
        esperandoSiguiente = false;

    }

    void Update()
    {
        if (!jugando)
            return;

        if (esperandoSiguiente)
        {
            // Si hay un golpe retrasado (contrahechizo), contamos los segundos
            if (danoEnemigoPendiente)
            {
                retrasoDanoEnemigo -= Time.deltaTime;
                if (retrasoDanoEnemigo <= 0f)
                {
                    if (animatorEnemigo != null)
                    {
                        animatorEnemigo.SetTrigger("RecibirAtaque");
                    }
                    danoEnemigoPendiente = false;
                }
            }

            // Si hay un ataque del enemigo retrasado (escudo), contamos 1 segundo
            if (ataqueEnemigoPendiente)
            {
                retrasoAtaqueEnemigo -= Time.deltaTime;
                if (retrasoAtaqueEnemigo <= 0f)
                {
                    if (animatorEnemigo != null)
                    {
                        animatorEnemigo.SetTrigger("Ataque");
                    }
                    ataqueEnemigoPendiente = false;
                }
            }

            contadorEspera -= Time.deltaTime;
            if (contadorEspera <= 2f)
            {
                if (animatorMago != null)
                {
                    animatorMago.SetBool("MantenerEscudo", false);
                }
            }

            if (contadorEspera <= 0f)
            {
                SiguienteRonda();
            }
            return;
        }

        // Cuenta atrás en segundos enteros
        contadorUnSegundo += Time.deltaTime;
        if (contadorUnSegundo >= 1f)
        {
            segundosRestantes--;
            contadorUnSegundo = 0f;
            textoTiempoRonda.text = "Tiempo: " + segundosRestantes + "s";
        }

        // Comprobar si mantiene el gesto correcto
        if (scriptGestos != null && scriptGestos.gestoActual == gestoPedido)
        {
            contadorMantener += Time.deltaTime;

            if (contadorMantener >= tiempoMantenerGesto)
            {
                RondaAcertada();
                return;
            }
        }
        else
        {
            contadorMantener = 0f;
        }

        // Si llega a 0 segundos, cuenta como fallo
        if (segundosRestantes <= 0)
        {
            RondaFallada();
        }
    }

    void RondaAcertada()
    {
        aciertos++;
        int puntosRonda = 100 + (segundosRestantes * 20);
        puntuacion += puntosRonda;

        textoFeedback.text = "¡Hechizo lanzado! +" + puntosRonda + " pts";
        ActualizarMarcador();

        if (animatorMago != null)
        {
            if (gestoPedido == "ManoAbierta")
            {
                retrasoAtaqueEnemigo = 1f;
                ataqueEnemigoPendiente = true;
                animatorMago.SetBool("MantenerEscudo", true);
                animatorMago.SetTrigger("Escudo");  
            }
                
            else if (gestoPedido == "PunoCerrado")
            {
                animatorMago.SetTrigger("Ataque");
                animatorEnemigo.SetTrigger("RecibirAtaque"); 
            }
            else if (gestoPedido == "PulgarArriba")
            {
                animatorMago.SetTrigger("Contrahechizo");
                retrasoDanoEnemigo = 3f;
                danoEnemigoPendiente = true;
            }
                
        }

        esperandoSiguiente = true;
        contadorEspera = tiempoEntreRondas;
    }

    void RondaFallada()
    {
        fallos++;
        textoFeedback.text = "¡Fallaste!";
        ActualizarMarcador();

        // El enemigo lanza el ataque y la maga recibe el golpe
        if (animatorEnemigo != null &&animatorMago != null)
        {
            animatorEnemigo.SetTrigger("Ataque");
            animatorMago.SetTrigger("RecibirAtaque");
        }

        esperandoSiguiente = true;
        contadorEspera = tiempoEntreRondas;
    }

    void ActualizarMarcador()
    {
        textoMarcador.text = "Aciertos: " + aciertos + "\nFallos: " + fallos + "\nPuntos: " + puntuacion;
    }

    void TerminarDuelo()
    {
        jugando = false;

        int recordActual = PlayerPrefs.GetInt("Record_Duelo", 0);
        if (puntuacion > recordActual)
        {
            PlayerPrefs.SetInt("Record_Duelo", puntuacion);
            PlayerPrefs.Save();
            recordActual = puntuacion;
        }

        panelResultado.SetActive(true);
        textoResultadoFinal.text =
            "¡Duelo terminado!\n\n" +
            "Aciertos: " + aciertos + " / " + totalRondas + "\n" +
            "Fallos: " + fallos + "\n" +
            "Puntuación final: " + puntuacion + "\n" +
            "Mejor récord: " + recordActual;
    }

    public void Reintentar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}