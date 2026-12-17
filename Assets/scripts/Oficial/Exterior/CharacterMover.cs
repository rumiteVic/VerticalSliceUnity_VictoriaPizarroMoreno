using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(GroundDetector))]
public class CharacterMover : MonoBehaviour
{
    public Camera cam;
    public float movementAcceleration;
    public float movementDeceleration;
    Vector3 currentMov;
    public float speedMovement;
    public float speedTurn;
    public float jumpForce;
    Rigidbody rb;
    GroundDetector gd;
    public float airSpeedFollowup = 1f;
    float airSpeedFollowupCurrent;
    InputSystem_Actions input;
    public Vector3 velocity { get; private set; }
    public float velocityAngular { get; private set; }
    public Vector3 velocityAxis { get; private set; }
    Quaternion velocityRotation;
    Vector3 lastPos;
    Quaternion lastRot;

    public Transform spawnPoint;

    public MainMenu_UI menu;
    public Libro libro;

    public Animator animator;
    public bool nope = false;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        gd = GetComponent<GroundDetector>();
        transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        gd.groundedUp.AddListener(DroppedOff);
        input = new InputSystem_Actions();
        input.Enable();
        Cursor.visible = false;
        Tutorial.Instance.MostrarUnaVez("salirEstudio", "Explore the place and take ingredients. You can jump by pressing Space");
    }
    private void Update()
    {
        if (nope)
        {
            return;
        }
        if (gd.grounded && input.Player.Jump.WasPressedThisFrame())
        {
            rb.linearVelocity = transform.up * jumpForce;
            animator.SetTrigger("Jump");

        }
        if (menu.isLibroAbierto && input.Player.Antes.WasPressedThisFrame())
        {
            libro.AnteriorPagina();
        }
        if (menu.isLibroAbierto && input.Player.Despues.WasPressedThisFrame())
        {
            libro.SiguientePagina();
        }
        //Inventario a secas
        if (menu.isHudAbierto && input.Player.Armarios.WasPressedThisFrame())
        {
            menu.SoloInventario();
        }
        if (menu.isLibroAbierto && !menu.isHudAbierto && input.Player.Libro.WasPressedThisFrame())
        {
            menu.AbrirYCerrarLibro();
        }
        //Abrir libro
        else if (menu.isHudAbierto && input.Player.Libro.WasPressedThisFrame())
        {
            menu.AbrirYCerrarLibro();
        }
        //Menu pausa
        if (menu.isHudAbierto && input.Player.Esc.WasPressedThisFrame())
        {
            menu.GoToPauseMenu();
        }
        animator.SetBool("isGrounded", gd.grounded);
    }
    void FixedUpdate()
    {
        Velocity();
        Movement();

        lastPos = transform.position;
        lastRot = transform.rotation;
    }
    void Velocity()
    {
        velocity = transform.InverseTransformDirection((transform.position - lastPos) / Time.fixedDeltaTime);
        velocityRotation = Quaternion.Inverse(lastRot) * transform.rotation;
        float _velocityAngular;
        Vector3 _velocityAxis;
        velocityRotation.ToAngleAxis(out _velocityAngular, out _velocityAxis);
        velocityAngular = _velocityAngular / Time.fixedDeltaTime;
        velocityAxis = _velocityAxis;
        if (Vector3.Dot(velocityAxis, transform.up) < 0)
        {
            velocityAngular *= -1;
        }

        airSpeedFollowupCurrent = Mathf.Clamp(airSpeedFollowupCurrent + Time.fixedDeltaTime, 0, airSpeedFollowup);
    }
    void Movement()
    {
        if (gd.grounded)
        {
            Vector3 mov = input.Player.Move.ReadValue<Vector2>();
            mov.z = mov.y;
            mov.y = 0;
            float magnitude = Mathf.Clamp01(mov.magnitude);
            if (magnitude > 0)
            {
                mov = cam.transform.TransformDirection(mov);

                mov.y = 0;

                mov = mov.normalized * magnitude;
            }

            Debug.DrawRay(transform.position, mov, Color.yellow);
            if (magnitude > currentMov.magnitude)
            {
                currentMov = Vector3.Lerp(currentMov, mov, movementAcceleration * Time.fixedDeltaTime);
            }
            else
            {
                currentMov = Vector3.Lerp(currentMov, mov, movementDeceleration * Time.fixedDeltaTime);
            }
            animator.SetFloat("Speed", mov.magnitude);
            Debug.DrawRay(transform.position, currentMov, Color.green);
            Quaternion rot = currentMov.magnitude > 0.01f ? Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(currentMov), speedTurn * Time.fixedDeltaTime) : transform.rotation;
            rb.Move(rb.position + currentMov * speedMovement * Time.fixedDeltaTime, rot);
        }
    }
    void DroppedOff()
    {
        if (airSpeedFollowupCurrent > 0)
        {
            rb.linearVelocity += transform.TransformDirection(velocity * airSpeedFollowupCurrent - rb.linearVelocity);
        }
        airSpeedFollowupCurrent = 0;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("GoToSpawn"))
        {
            transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        }
    }

    private void OnDestroy()
    {
        input.Disable();
        input.Dispose();

    }
}
