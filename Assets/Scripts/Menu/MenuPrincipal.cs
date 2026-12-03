using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject panelInstrucciones;
    public GameObject panelRecords;
    public TMP_Text textoRecords;

    private void Start()
    {
        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(false);
        }

        if (panelRecords != null)
        {
            panelRecords.SetActive(false);
        }

        ActualizarRecords();
    }

    public void JugarNivel(string nombreDelNivel)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreDelNivel);
    }

    public void AbrirInstrucciones()
    {
        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(true);
        }
    }

    public void CerrarInstrucciones()
    {
        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(false);
        }
    }

    public void AbrirRecords()
    {
        ActualizarRecords();

        if (panelRecords != null)
        {
            panelRecords.SetActive(true);
        }
    }

    public void CerrarRecords()
    {
        if (panelRecords != null)
        {
            panelRecords.SetActive(false);
        }
    }

    public void ActualizarRecords()
    {
        if (textoRecords == null) return;

        int recordPociones = PlayerPrefs.GetInt("Record_Pociones", 0);
        int recordEsfera = PlayerPrefs.GetInt("Record_Esfera", 0);
        int recordHechizos = PlayerPrefs.GetInt("Record_Hechizos", 0);
        int recordDuelo = PlayerPrefs.GetInt("Record_Duelo", 0);

        textoRecords.text =
            $"Pociones: {recordPociones}\n" +
            $"Esfera: {recordEsfera}\n" +
            $"Hechizos: {recordHechizos}\n" +
            $"Duelo: {recordDuelo}";
    }

    public void Salir()
    {
        Application.Quit();
    }
}
