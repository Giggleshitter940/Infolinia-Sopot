using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    
    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 moveInput;
    private Camera cam;
    private Vector2 lookDirection;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        cam = Camera.main;
    }

    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = cam.ScreenToWorldPoint(mouseScreen);
        lookDirection =  mouseWorld - rb.position;
    }
 
    void FixedUpdate()
    {
        rb.linearVelocity = moveInput* moveSpeed;
        float angle = Mathf.Atan2(lookDirection.y, lookDirection.x) * Mathf.Rad2Deg;
        rb.rotation = angle;
    }
}
