using UnityEngine;

public class FirstPersonMover : MonoBehaviour
{
    private InputSystem_Actions input;
    public float speed = 3f;
    public Rigidbody rb;

    public LayerMask layerMask;
    public bool grounded = false;

    public Vector3 offset;
    public float radius;
    public float distance;

    Vector2 move;
    public Raycast cast;
    public NewRotationCamera rotCam;

    //For maqueta
    bool canF = false;
    bool isWatching = false;
    bool hasPocion = true;

    //For pocion
    public PocionObjeto pocion; //Pocion actual en uso
    public Pociones datosPocion1; //Pocion en mano 1
    public Pociones datosPocion2; //Pocion en mano 2

    private int usosPocion1 = 0;
    private int usosPocion2 = 0;

    public Transform whereMano;

    //Mortero
    bool canMortero = false;
    public bool usandoMortero = false;
    public Transform maza;
    public BoxCollider zonaMovimientoMaza;
    public Mortero mortero;

    private bool agarrandoMaza = false;
    public float margenMaza = 0.05f;
    //Se dibujan 2 esferas, la segunda detectará si hay suelo o no
    private void OnDrawGizmos()
    {
        //Inicial
        Gizmos.DrawWireSphere(transform.position + offset, radius);

        //Final
        Gizmos.DrawWireSphere((transform.position + offset) + Vector3.down * distance, radius);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        input = new InputSystem_Actions();
        input.Player.Enable();
        rb = GetComponent<Rigidbody>();
        canF = false;
        isWatching = false;
        hasPocion = true;
    }

    void FixedUpdate()
    {
        //Miramos a que dirección va y la normalizamos ya que la velocidad es lo que hace que vaya más rápido
        Vector3 dirMov = (transform.forward * move.y + transform.right * move.x).normalized;

        //Creamos un raycast hit para mirar si la esfera detecta el suelo o algo en donde esta
        RaycastHit hit;
        if (Physics.SphereCast(transform.position + offset, radius, Vector3.down, out hit, distance))
        {
            //Si lo detecta es que tocamos suelo y dependiendo de la dirección que vayamos tendrá una velocidad multiplicada u otra
            grounded = true;
            rb.MovePosition(transform.position + dirMov * Time.fixedDeltaTime * speed);
        }//Si no toca el suelo no podrá sprintar y todas sus velocidades se reducirán a la mitad en todas direcciones y dirá que no está tocando el suelo
        else
        {
            grounded = false;
        }
    }
    // Update is called once per frame
    void Update()
    {
        // ---- F: entrar o salir ----
        if (rotCam.vista != NewRotationCamera.WhereMiro.Transicion && input.Player.Interact.WasPressedThisFrame())
        {
            if (rotCam.vista != NewRotationCamera.WhereMiro.Ojos) rotCam.IrA(NewRotationCamera.WhereMiro.Ojos);
            else if (canMortero)
            {
                rotCam.IrA(NewRotationCamera.WhereMiro.Mortero);
                mortero.AbrirMenu();
                cast.canRaycastMortero = true;
                Cursor.visible = cast.canRaycastMortero;
                Cursor.lockState = cast.canRaycastMortero ? CursorLockMode.None : CursorLockMode.Locked;
                if (!cast.canRaycastMortero) agarrandoMaza = false;
            }

            else if (canF)
            {
                rb.constraints |= RigidbodyConstraints.FreezeRotationY;
                rotCam.IrA(NewRotationCamera.WhereMiro.Maqueta);
                isWatching = true;
                cast.canRaycast = hasPocion;
            }
            if (rotCam.vista != NewRotationCamera.WhereMiro.Transicion && rotCam.vista != NewRotationCamera.WhereMiro.Ojos && input.Player.Interact.WasPressedThisFrame())
            {
                rotCam.IrA(NewRotationCamera.WhereMiro.Ojos);
                cast.canRaycast = false;
                isWatching = false;
                rb.constraints &= ~RigidbodyConstraints.FreezeRotationY;
            }

        }

        // ---- Sin movimiento salvo en vista normal (incluye la transición) ----
        if (rotCam.vista != NewRotationCamera.WhereMiro.Ojos && !isWatching && !cast.canRaycastMortero)
        {
            mortero.CerrarMenu();
            move = Vector2.zero;
            return;
        }
        move = rotCam.vista == NewRotationCamera.WhereMiro.Ojos
            ? input.Player.Move.ReadValue<Vector2>()
            : Vector2.zero;

        // ---- Lanzar poción en la maqueta ----
        if (input.Player.Attack.WasPressedThisFrame() && hasPocion && isWatching)
        {
            if (cast.objetoDetectado && pocion != null)
            {
                Vector3 bolaPosition = new Vector3(cast.bola.transform.position.x, cast.bola.transform.position.y + 3f, cast.bola.transform.position.z);
                Instantiate(pocion.datosPocion.prefab, bolaPosition, transform.rotation);
                pocion.QuitarUsos();

                if (pocion.datosPocion == datosPocion1) usosPocion1 = pocion.usosRestantes;
                else if (pocion.datosPocion == datosPocion2) usosPocion2 = pocion.usosRestantes;

                if (pocion.usosRestantes <= 0)
                {
                    Destroy(pocion.gameObject);
                    pocion = null;
                    hasPocion = false;
                }
            }
        }

        // ---- Maza ----
        if (cast.canRaycastMortero && input.Player.Attack.WasPressedThisFrame())
        {
            if (agarrandoMaza) agarrandoMaza = false;
            else if (cast.objetoDetectadoMortero != null && cast.objetoDetectadoMortero.transform == maza)
                agarrandoMaza = true;
        }
        if (cast.canRaycastMortero && agarrandoMaza) MoverMaza();

        if (input.Player.Pocion1.WasPressedThisFrame()) PocionEnUso(1);
        if (input.Player.Pocion2.WasPressedThisFrame()) PocionEnUso(2);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Maqueta"))
        {
            canF = true;
        }
        if (other.gameObject.CompareTag("Mortero"))
        {
            canMortero = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Maqueta"))
        {
            canF = false;
        }
        if (other.gameObject.CompareTag("Mortero"))
        {
            if (usandoMortero)
            {
                cast.canRaycastMortero = false;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.None;
                canMortero = false;
                usandoMortero = false;
            }
        }
    }
    public void PocionEnUso(int cual)
    {
        Pociones datos;
        int usos = 0;
        switch (cual)
        {
            case 1:
                datos = datosPocion1;
                usos = usosPocion1;
                break;
            case 2:
                datos = datosPocion2;
                usos = usosPocion2;
                break;
            default:
                datos = null;
                usos = 0;
                break;
        }
        if (pocion != null)
        {
            Destroy(pocion.gameObject);
            pocion = null;
        }
        if (datos == null || datos.prefabBotella == null || usos <= 0)
        {
            hasPocion = false;
            cast.canRaycast = false;
            return;
        }
        
        GameObject objPocion = Instantiate(datos.prefabBotella, whereMano.position, whereMano.rotation, whereMano);
        pocion = objPocion.GetComponent<PocionObjeto>();
        pocion.datosPocion = datos;
        pocion.usosRestantes = usos;
        hasPocion = true;
        if (isWatching) cast.canRaycast = true;
    }

    public bool CanCogerPocionYObtenerPocion(Pociones nuevaPocion)
    {
        if(nuevaPocion == null) return false;

        if (usosPocion1 <= 0)
        {
            datosPocion1 = nuevaPocion;
            usosPocion1 = nuevaPocion.usosTotales;
            PocionEnUso(1);
            return true;
        }

        if (usosPocion2 <= 0)
        {
            datosPocion2 = nuevaPocion;
            usosPocion2 = nuevaPocion.usosTotales;
            PocionEnUso(2);
            return true;
        }

        return false;
    }



    private void MoverMaza()
    {
        if (!agarrandoMaza)
            return;

        // Plano vertical de movimiento de la maza
        Plane plano = new Plane(
            zonaMovimientoMaza.transform.forward,
            maza.position
        );

        Ray ray = cast.cam.ScreenPointToRay(Input.mousePosition);

        if (plano.Raycast(ray, out float distancia) && distancia >= 0)
        {
            Vector3 punto = ray.GetPoint(distancia);

            Vector3 posicionLocal =
                zonaMovimientoMaza.transform.InverseTransformPoint(punto);

            Vector3 centro = zonaMovimientoMaza.center;
            Vector3 mitad = zonaMovimientoMaza.size / 2f;

            // Izquierda y derecha: X
            posicionLocal.x = Mathf.Clamp(
                posicionLocal.x,
                centro.x - mitad.x + margenMaza,
                centro.x + mitad.x - margenMaza
            );

            // Arriba y abajo: Y
            posicionLocal.y = Mathf.Clamp(
                posicionLocal.y,
                centro.y - mitad.y + margenMaza,
                centro.y + mitad.y - margenMaza
            );

            // Conservamos la profundidad: Z
            Vector3 actualLocal =
                zonaMovimientoMaza.transform.InverseTransformPoint(maza.position);

            posicionLocal.z = actualLocal.z;

            maza.position =
                zonaMovimientoMaza.transform.TransformPoint(posicionLocal);
        }
    }

}
