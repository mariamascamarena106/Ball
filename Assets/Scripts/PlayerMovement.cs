using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movimiento")]
    [SerializeField] private float fuerzaSalto;
    [SerializeField] private float fuerzaMovimiento;

    [Header("Refs")]
    [SerializeField] private Camera camara;
    [SerializeField] private GameObject personaje;
    [SerializeField] private Transform pivoteCam;
    [SerializeField] private Transform playerGroundTransform;


    private PlayerInput input;
    private Rigidbody rb;
    private Vector3 fuerzaDireccion;
    private bool IsGrounded;
    private bool VamosLento;
    private bool VamosRapido;
    private InputAction mover;
    private InputAction saltar;

    void Start()
    {
     
        rb = GetComponent<Rigidbody>();
        input = GetComponent<PlayerInput>();

        mover = input.actions["Move"];
        saltar = input.actions["Jump"];
    }

    // Update is called once per frame
    void Update()
    {
        IsGrounded = Physics.Raycast(playerGroundTransform.position, Vector3.down, 0.1f);
    }

    private void FixedUpdate()
    {
        rb.AddForce(fuerzaDireccion, ForceMode.Force);

        if (VamosLento)
        {
            rb.linearVelocity = new Vector3(
                Mathf.Clamp(rb.linearVelocity.x, -2f, 5f),
                Mathf.Clamp(rb.linearVelocity.y, -2f, 5f), 
                Mathf.Clamp(rb.linearVelocity.z, -2f, 5f));
        }
    }

    
    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector3 movement = context.ReadValue<Vector2>();

        fuerzaDireccion.x = movement.x * fuerzaMovimiento;
        fuerzaDireccion.z = movement.y * fuerzaMovimiento;

        Debug.Log("Movimiento: " + movement);
    }


    public void Jump(InputAction.CallbackContext context)
    {

        if (context.performed && IsGrounded)
        {
            Debug.Log("Salto");
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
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
        
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Lento"))
        {
            VamosLento = false;
            fuerzaMovimiento = 11f;
            fuerzaSalto = 5f;
        }

    }
}
