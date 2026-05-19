using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    
    public float moveSpeed = 5.0f;
    public Camera playerCamera;
    private Rigidbody2D rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Bloquea la rotación física para que no se caiga el cubo
        rb.freezeRotation = true;
        
        
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
        RotateTowardsMouse();
    }

    void MovePlayer()
    {
        // Inputs wasd
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Dirección según hacia donde mira el personaje
        Vector2 moveDirection = transform.forward * vertical + transform.right * horizontal;

        // Movimiento
        Vector3 velocity = moveDirection.normalized * moveSpeed;

        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);
    }

    void RotateTowardsMouse()
    {
        // Rayo desde la cámara al ratón
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);

        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        float rayLength;

        if (groundPlane.Raycast(ray, out rayLength))
        {
            Vector3 pointToLook = ray.GetPoint(rayLength);

            Vector3 direction = (pointToLook - transform.position).normalized;

            direction.y = 0f;

            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }
}
