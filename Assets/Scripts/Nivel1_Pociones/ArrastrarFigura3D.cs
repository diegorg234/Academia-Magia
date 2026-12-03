using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class ArrastrarFigura3D : MonoBehaviour
{
    
    public MonoBehaviour movimientoAutomatico;
    public bool usarAnimaciones = false;

    private Camera camara;
    private Rigidbody rb;
    private Animator animator;
    private Plane plano;
    private Vector3 desplazamiento;
    private bool arrastrando;
    private bool tactil;

    void Start()
    {
        
        camara = Camera.main;
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        
        if (!arrastrando)
        {
            if (Touchscreen.current != null &&
                Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
                Coger(Touchscreen.current.primaryTouch.position.ReadValue(), true);
            else if (Mouse.current != null &&
                     Mouse.current.leftButton.wasPressedThisFrame)
                Coger(Mouse.current.position.ReadValue(), false);
            return;
        }

        // Si lo tenemos cogido, seguimos el dedo o el ratón.
        if (tactil)
        {
            if (Touchscreen.current == null ||
                !Touchscreen.current.primaryTouch.press.isPressed)
                Soltar();
            else
                Mover(Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else
        {
            if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
                Soltar();
            else
                Mover(Mouse.current.position.ReadValue());
        }
    }

    void Coger(Vector2 posicion, bool esTactil)
    {
       
        Ray rayo = camara.ScreenPointToRay(posicion);

        
        if (!Physics.Raycast(rayo, out RaycastHit hit) ||
            !hit.collider.transform.IsChildOf(transform))
            return;

        arrastrando = true;
        tactil = esTactil;

        
        if (movimientoAutomatico != null)
            movimientoAutomatico.enabled = false;

        
        plano = new Plane(Vector3.up, transform.position);
        plano.Raycast(rayo, out float distancia);

       
        desplazamiento = transform.position - rayo.GetPoint(distancia);

       
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        if (usarAnimaciones && animator != null)
        {
            animator.ResetTrigger("Idle");
            animator.SetTrigger("Run");
        }
    }

    void Mover(Vector2 posicion)
    {
        // Calculamos dónde toca el rayo el plano horizontal.
        Ray rayo = camara.ScreenPointToRay(posicion);
        if (plano.Raycast(rayo, out float distancia))
            transform.position = rayo.GetPoint(distancia) + desplazamiento;
    }

    public void Soltar()
    {
        arrastrando = false;

        
        rb.isKinematic = false;

        
        if (movimientoAutomatico != null)
            movimientoAutomatico.enabled = true;

        if (usarAnimaciones && animator != null)
        {
            animator.ResetTrigger("Run");
            animator.ResetTrigger("Idle");
            
            animator.SetTrigger(movimientoAutomatico != null ? "Run" : "Idle");
        }
    }
}