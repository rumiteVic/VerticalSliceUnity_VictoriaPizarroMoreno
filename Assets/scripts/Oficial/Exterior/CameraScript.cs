using UnityEngine;
using UnityEngine.InputSystem;
public class CameraScript : MonoBehaviour
{
    private InputSystem_Actions input;
    public Camera cam;
    public Transform player;
    public float sensibility = 0.15f;
    public float distance = 8f;
    float speed = 3f;

    float x;
    float y;

    Vector3 cameraPlace;
    Quaternion rotation;
    Vector3 offset;
    Vector3 dir;
    public LayerMask layerMask;

    Vector3 cameraOffset;
    public MainMenu_UI menu;

    void Start()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();
        cam = Camera.main;
        x = cam.transform.rotation.x;
        y = cam.transform.rotation.y;
    }

    void Update()
    {
        if (!menu.isHudAbierto)
        {
            return;
        }
        else
        {
            //Obtiene la posición del mouse en la pantalla y se multiplica por la sensibilidad
            Vector2 mouse = Mouse.current.delta.ReadValue() * sensibility;

            //Se cambia la rotación de la x y las y en base de la posición del mouse
            x += mouse.x;
            y -= mouse.y;

            //Aquí se guarda la rotación de x e y
            rotation = Quaternion.Euler(y, x, 0f);
            //Se multiplca la rotación por el offset a ponerse para tener la cámara puesta ligeramente a la derecha
            offset = rotation * new Vector3(0f, 0f, -distance);
            //Se pone la cámara en la posición del player y con el offset concreto
            cameraPlace = player.position + offset;

            RaycastHit hit;
            dir = (cameraPlace - player.position).normalized;
            if (Physics.SphereCast(player.position, 0.2f, dir, out hit, distance, layerMask))
            {
                cameraPlace = hit.point;
            }
            else
            {
                cameraPlace = Vector3.Lerp(transform.position, cameraPlace, Time.deltaTime * speed);
            }
            cameraOffset = new Vector3(player.position.x + 0.5f, player.position.y, player.position.z);
            transform.position = cameraPlace;
            transform.LookAt(cameraOffset);
        }
    }
}
