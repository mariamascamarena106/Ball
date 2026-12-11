using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movimiento")]
    [SerializeField] private float fuerzaSalto;
    [SerializeField] private float fuerzaMovimiento;
    private float sensibilidadMouse = 0.12f;
    private float inclinacion;

    [Header("Refs")]
    [SerializeField] private Camera camara;
    [SerializeField] private GameObject personaje;
    [SerializeField] private Transform pivoteCam;
    [SerializeField] private Transform playerGroundTransform;
    [SerializeField] private Vector3 inicio;


    private PlayerInput input;
    private Rigidbody rb;
    private Vector3 fuerzaDireccion;
    private bool IsGrounded;
    private bool VamosLento;
    private bool VamosRapido;
    private InputAction mover;
    private InputAction saltar;
    private InputAction mirar;

    void Start()
    {

        transform.position = inicio;

        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();

        mover = input.actions["Move"];
        saltar = input.actions["Jump"];
        mirar = input.actions["Look"];
    }

    // Update is called once per frame
    void Update()
    {
        IsGrounded = Physics.Raycast(playerGroundTransform.position, Vector3.down, 0.15f);

        GirarCamara();

        if (transform.position.y <= -10f)
        {
            transform.position = inicio;
            Debug.Log("Has muerto");
            rb.linearVelocity = new Vector3(0f, 0f, 0f);
        }
    }

    private void FixedUpdate()
    {
        rb.AddForce(fuerzaDireccion, ForceMode.Force);

        if (VamosRapido)
        {
            rb.linearVelocity = new Vector3(
                Mathf.Clamp(rb.linearVelocity.x, -25f, 25f),
                Mathf.Clamp(rb.linearVelocity.y, -25f, 25f),
                Mathf.Clamp(rb.linearVelocity.z, -25f, 25f));
        }

        if (VamosLento)
        {
            rb.linearVelocity = new Vector3(
                Mathf.Clamp(rb.linearVelocity.x, -2f, 2f),
                Mathf.Clamp(rb.linearVelocity.y, -2f, 2f), 
                Mathf.Clamp(rb.linearVelocity.z, -2f, 2f));
        }
    }

    
    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector2 entrada = context.ReadValue<Vector2>();
        Vector3 movement = context.ReadValue<Vector2>();

        Vector3 direccion = transform.right * entrada.x + transform.forward * entrada.y;

        direccion = Vector3.ClampMagnitude(direccion, 1f);
        fuerzaDireccion = direccion * fuerzaMovimiento;
    }


    public void Jump(InputAction.CallbackContext context)
    {

        if (context.performed && IsGrounded)
        {
            Debug.Log("Salto");
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
    }
    void GirarCamara()
    {
        Vector2 delta = mirar.ReadValue<Vector2>();

        transform.Rotate(Vector3.up * delta.x * sensibilidadMouse);


        inclinacion -= (delta.y * sensibilidadMouse);

        inclinacion = Mathf.Clamp(inclinacion, -50f, 50f);

        pivoteCam.localRotation = Quaternion.Euler(inclinacion, 180f, 0f);

    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Lento"))
        {
            VamosLento = true;
            fuerzaMovimiento = 7f;
            fuerzaSalto = 3.5f;
            rb.linearVelocity *= 0.2f;
        }

        if (other.CompareTag("Rápido"))
        {
            VamosRapido = true;
            fuerzaMovimiento = 15f;
            rb.linearVelocity *= 2f;
        }

        if (other.CompareTag("Win"))
        {
            Debug.Log("Has ganado");
        }

        if (other.CompareTag("Muerte"))
        {
            transform.position = inicio;
            Debug.Log("Has muerto");
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Lento"))
        {
            VamosLento = false;
            fuerzaMovimiento = 11f;
            fuerzaSalto = 5f;
        }

        if (other.CompareTag("Rápido"))
        {
            VamosRapido = false;
            fuerzaMovimiento = 11f;
            fuerzaSalto = 5f;
        }
    }
}
