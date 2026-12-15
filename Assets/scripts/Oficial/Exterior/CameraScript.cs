using UnityEngine;
using UnityEngine.InputSystem;

public class CameraScript : MonoBehaviour
{
    public Camera cam;
    public Transform player;
    public float sensibility = 0.15f;
    public float distance = 5f;
    public float collisionRadius = 0.2f;
    public float collisionBuffer = 0.1f;
    public float smoothSpeed = 15f;
    public LayerMask layerMask;
    public MainMenu_UI menu;

    float x;
    float y;
    float currentDistance;

    void Start()
    {
        cam = Camera.main;
        Vector3 angles = transform.eulerAngles;
        x = angles.y;
        y = angles.x;
        currentDistance = distance;
    }

    void Update()
    {
        if (!menu.isHudAbierto) return;

        Vector2 mouse = Mouse.current.delta.ReadValue() * sensibility;
        x += mouse.x;
        y -= mouse.y;
        y = Mathf.Clamp(y, -30f, 70f);
    }

    //Movimiento camara
    void LateUpdate()
    {
        if (!menu.isHudAbierto) return;

        Quaternion rotation = Quaternion.Euler(y, x, 0f);

        // Punto al que mira la cámara (ligeramente a la derecha del player)
        Vector3 target = player.position + rotation * Vector3.right * 0.5f;

        // Dirección desde el player hacia la cámara
        Vector3 dir = rotation * Vector3.back;

        // Distancia según colisiones
        float targetDistance = distance;
        if (Physics.SphereCast(player.position, collisionRadius, dir, out RaycastHit hit, distance, layerMask))
        {
            targetDistance = Mathf.Max(hit.distance - collisionBuffer, 0.5f);
        }

        // Si hay colisión, se acerca al instante, si no, se aleja suavemente
        if (targetDistance < currentDistance)
        {
            currentDistance = targetDistance;
        }

        else
        {
            currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * smoothSpeed);
        }
        transform.position = player.position + dir * currentDistance;
        transform.LookAt(target);
    }
}