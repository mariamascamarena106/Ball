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


  

    private PlayerInput input;
    private Rigidbody rb;

    private Vector3 fuerzaDireccion;

    private InputAction mover;
    private InputAction saltar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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

        Vector3 movement = mover.ReadValue<Vector2>();

        fuerzaDireccion.x = movement.x * fuerzaMovimiento;
        fuerzaDireccion.y = movement.y * fuerzaMovimiento;

        
    }

    private void FixedUpdate()
    {
        rb.AddForce(fuerzaDireccion, ForceMode.Force);
    }

    public void Jump(InputAction.CallbackContext context)
    {
        Vector3 jump = saltar.ReadValue<Vector2>();

        if (context.performed)
        {
            Debug.Log("Salto");
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
        }
    }

}
