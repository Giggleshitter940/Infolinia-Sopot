using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private float lookAhead = 0.25f;
    [SerializeField] private float maxLookDistance = 1.5f;
    
    private Camera cam;
    private Vector3 velocity;
    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector2 mouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 cameraPos = transform.position;
        Vector2 offset = (mouseWorld - cameraPos) * lookAhead;
        offset = Vector2.ClampMagnitude(offset, maxLookDistance);
        
        Vector3 desired = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z);
        
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }
}
