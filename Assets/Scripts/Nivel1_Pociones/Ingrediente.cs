using UnityEngine;

public class Ingrediente : MonoBehaviour
{
    public string nombreIngrediente;

    private Vector3 posicionInicial;
    private Rigidbody rb;
    private ArrastrarFigura3D arrastrar;

    void Start()
    {
        posicionInicial = transform.position;
        rb = GetComponent<Rigidbody>();
        arrastrar = GetComponent<ArrastrarFigura3D>();
    }

    void Update()
    {
        if (transform.position.y < -5f)
        {
            VolverAlInicio();
        }
    }

    public void VolverAlInicio()
    {
        if (arrastrar != null)
        {
            arrastrar.Soltar();
        }

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        transform.position = posicionInicial;
    }
}