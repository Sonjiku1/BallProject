
using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    private PlayerInput playerInput;
    private Rigidbody rb;

    private InputAction move;
    private InputAction Jump;

    public float force = 10f;
    public float jumpForce = 5f;

    private bool canJump = false;
    private bool jumpRequested = false;

    void Start()
    {
        // Obtener componentes
        playerInput = GetComponent<PlayerInput>();
        rb = GetComponent<Rigidbody>();

        // Obtener acciones
        move = playerInput.actions["move"];
        Jump = playerInput.actions["Jump"];

        // Callback del salto
        Jump.performed += context =>
        {
            if (canJump)
            {
                jumpRequested = true;
                canJump = false;
            }
        };
    }

    void FixedUpdate()
    {
        // Leer movimiento
        Vector2 direction = move.ReadValue<Vector2>();

        Vector3 movement = new Vector3(direction.x, 0, direction.y);

        // Mover la bola
        rb.AddForce(movement * force, ForceMode.Force);

        // Aplicar salto
        if (jumpRequested)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpRequested = false;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f && rb.linearVelocity.y <= 0.1f)
            {
                canJump = true;
                break;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        canJump = false;
    }
}
