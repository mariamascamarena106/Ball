using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movimiento")]
    [SerializeField] private float velocidad;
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
        Debug.Log(IsGrounded);
    }

    private void FixedUpdate()
    {
        rb.AddForce(fuerzaDireccion, ForceMode.Force);
    }

    
    public void OnMovement(InputAction.CallbackContext context)
    {
        Vector3 movement = context.ReadValue<Vector2>();

        fuerzaDireccion.x = movement.x * fuerzaMovimiento * velocidad;
        fuerzaDireccion.z = movement.y * fuerzaMovimiento * velocidad;

    }


    public void Jump(InputAction.CallbackContext context)
    {

        if (context.performed && IsGrounded)
        {
            Debug.Log("Salto");
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
    }

}
