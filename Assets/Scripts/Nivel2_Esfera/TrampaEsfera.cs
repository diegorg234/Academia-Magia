using UnityEngine;

public class TrampaEsfera : MonoBehaviour
{
    public EsferaManager manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            manager.RegistrarCaida();
        }
    }
}