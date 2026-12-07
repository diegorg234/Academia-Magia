using UnityEngine;

public class MetaEsfera : MonoBehaviour
{
    public EsferaManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager.TerminarJuego();
        }
    }
}