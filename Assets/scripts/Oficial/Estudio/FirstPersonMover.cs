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

    // MAQUETA
    bool canF = false;
    bool isWatching = false;
    bool hasPocion = false;

    // POCIONES
    public InventarioPociones inventarioPociones;
    public MostrarTexto leTexto;
    public PocionObjeto pocion;

    public Transform whereMano;

    // 1 o 2: botella seleccionada
    private int pocionSeleccionada = 1;

    // MORTERO
    bool canMortero = false;

    public bool usandoMortero = false;

    public Transform maza;
    public BoxCollider zonaMovimientoMaza;
    public Mortero mortero;

    private bool agarrandoMaza = false;

    public float margenMaza = 0.05f;

    public MainMenu_UI menu;
    public Libro libro;

    public Transform spawnPoint;

    // CALDERO
    public Caldero caldero;

    bool canUsarCaldero = false;
    bool usandoCaldero = false;

    //Armarios
    bool armarioItem = false;
    bool usandoArmarioItem = false;
    bool armarioPocion = false;
    bool usandoArmarioPocion = false;

    public bool nope = false;
    private void Start()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();
        rb = GetComponent<Rigidbody>();
        transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        canF = false;
        isWatching = false;
        hasPocion = false;
        Cursor.visible = true;
        rb.linearVelocity = Vector3.zero;
        inventarioPociones = InventarioPociones.Instance;
        // Nos suscribimos para que la botella de la mano se actualice sola.
        if (inventarioPociones != null)
        {
            inventarioPociones.OnJugadorCambiado += ActualizarPocionEquipada;
        }

        // Equipamos inicialmente la poción del hueco 1.
        PocionEnUso(1);
    }
    private void OnDestroy()
    {
        if (inventarioPociones != null)
        {
            inventarioPociones.OnJugadorCambiado -= ActualizarPocionEquipada;
        }
    }

    //Se dibujan 2 esferas, la segunda detectará si hay suelo o no
    private void OnDrawGizmos()
    {
        //Inicial
        Gizmos.DrawWireSphere(transform.position + offset, radius);

        //Final
        Gizmos.DrawWireSphere((transform.position + offset) + Vector3.down * distance, radius);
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

    private void Update()
    {
        if (inventarioPociones == null)
            return;

        if (nope)
            return;
        // INTERACTUAR
        if (rotCam.vista != NewRotationCamera.WhereMiro.Transicion &&
            input.Player.Interact.WasPressedThisFrame())
        {
            if (usandoCaldero)
            {
                // Cerrar el caldero
                if (caldero != null)
                    caldero.CerrarCaldero();

                usandoCaldero = false;
                rotCam.vista = NewRotationCamera.WhereMiro.Ojos;
            }
            else if (rotCam.vista != NewRotationCamera.WhereMiro.Ojos)
            {
                // Salimos de la vista actual.
                rotCam.IrA(NewRotationCamera.WhereMiro.Ojos);

                cast.canRaycast = false;
                isWatching = false;

                if (usandoMortero)
                {
                    usandoMortero = false;
                    cast.canRaycastMortero = false;
                    agarrandoMaza = false;

                    if (mortero != null)
                        mortero.CerrarMenu();
                }
            }
            else if (canUsarCaldero)
            {
                usandoCaldero = true;
                caldero.AbrirCaldero();
                rotCam.vista = NewRotationCamera.WhereMiro.Caldero;
            }
            else if (canMortero)
            {
                rotCam.IrA(NewRotationCamera.WhereMiro.Mortero);
                usandoMortero = true;

                if (mortero != null)
                    mortero.AbrirMenu();

                cast.canRaycastMortero = true;
            }
            else if (canF)
            {
                rotCam.IrA(NewRotationCamera.WhereMiro.Maqueta);
                isWatching = true;
                cast.canRaycast = TienePocionEquipada();
                if (cast.canRaycast)
                {
                    Tutorial.Instance.MostrarUnaVez("usarPocion", "¡Use them on the model! They have many different effects and can change the world.");
                }
            }
        }

        // CAMBIAR POCIONES CON 1 Y 2
        if (input.Player.Pocion1.WasPressedThisFrame())
        {
            PocionEnUso(1);
        }

        if (input.Player.Pocion2.WasPressedThisFrame())
        {
            PocionEnUso(2);
        }

        if (usandoCaldero && caldero != null && input.Player.Calentar.WasPressedThisFrame())
        {
            caldero.IniciarCoccion();
        }

        if (input.Player.Armarios.WasPressedThisFrame())
        {
            if (usandoArmarioItem)
            {
                rotCam.vista = NewRotationCamera.WhereMiro.Ojos;
                usandoArmarioItem = false;
                menu.CerrarTodoInventario();
            }
            else if (usandoArmarioPocion)
            {
                rotCam.vista = NewRotationCamera.WhereMiro.Ojos;
                usandoArmarioPocion = false;
                menu.CerrarTodoInventario();
            }
            else if (armarioItem)
            {
                rotCam.vista = NewRotationCamera.WhereMiro.Caldero;
                usandoArmarioItem = true;
                menu.AbrirArmarioItems();
            }
            else if (armarioPocion)
            {
                rotCam.vista = NewRotationCamera.WhereMiro.Caldero;
                usandoArmarioPocion = true;
                menu.AbrirArmarioPociones();
            }
        }

        // MOVIMIENTO
        if (rotCam.vista == NewRotationCamera.WhereMiro.Ojos &&
            !usandoArmarioItem &&!usandoArmarioPocion &&
            !usandoCaldero &&!usandoMortero)
        {
            move = input.Player.Move.ReadValue<Vector2>();
        }
        else
        {
            move = Vector2.zero;
        }

        if (rotCam.vista != NewRotationCamera.WhereMiro.Ojos && !isWatching && !cast.canRaycastMortero)
        {
            return;
        }

        // LANZAR GOTA EN LA MAQUETA
        if (input.Player.Attack.WasPressedThisFrame() &&hasPocion && isWatching)
        {
            if (cast.objetoDetectado &&
                cast.bola != null &&
                pocion != null)
            {
                if (!cast.puedeLanzar)
                {
                    if (leTexto != null)
                        leTexto.MostrarMensaje();

                    Debug.Log("Aquí no se puede lanzar una poción");
                    return;
                }
                else
                {
                    Pociones datos = inventarioPociones.ObtenerPocion(pocionSeleccionada - 1);

                    if (datos != null && datos.prefab != null)
                    {
                        Vector3 puntoGota = new Vector3(cast.bola.transform.position.x, cast.bola.transform.position.y + 3f, cast.bola.transform.position.z);

                        // Creamos la gota.
                        Instantiate(datos.prefab, puntoGota, transform.rotation);

                        // Descontamos un uso del inventario.
                        inventarioPociones.GastarUso(pocionSeleccionada - 1);
                    }
                }
                
            }
        }

        // MAZA DEL MORTERO
        if (cast.canRaycastMortero && input.Player.Attack.WasPressedThisFrame())
        {
            if (agarrandoMaza)
            {
                agarrandoMaza = false;
            }
            else if (cast.objetoDetectadoMortero != null &&
                     cast.objetoDetectadoMortero.transform == maza)
            {
                agarrandoMaza = true;
            }
        }

        if (cast.canRaycastMortero && agarrandoMaza)
        {
            MoverMaza();
        }

        //Pasar a anterior pagina
        if(menu.isLibroAbierto && input.Player.Antes.WasPressedThisFrame())
        {
            libro.AnteriorPagina();
        }
        //Pasar a pagina siguiente
        if(menu.isLibroAbierto && input.Player.Despues.WasPressedThisFrame())
        {
            libro.SiguientePagina();
        }
        //Inventario a secas
        if (menu.isHudAbierto && !armarioItem && !armarioPocion && input.Player.Armarios.WasPressedThisFrame())
        {
            if (menu.isHudAbierto)
            {
                menu.SoloInventario();
            }
            else
            {
                menu.CerrarTodoInventario();
            }
        }
        if(menu.isLibroAbierto && !menu.isHudAbierto && input.Player.Libro.WasPressedThisFrame())
        {
            menu.AbrirYCerrarLibro();
        }
        //Abrir libro
        else if (menu.isHudAbierto && input.Player.Libro.WasPressedThisFrame())
        {
            menu.AbrirYCerrarLibro();
        }
        //Menu pausa
        if(menu.isHudAbierto && input.Player.Esc.WasPressedThisFrame())
        {
            menu.GoToPauseMenu();
        }
    }

    // EQUIPAR POCIONES
    public void PocionEnUso(int cual)
    {
        if (cual < 1 || cual > 2)
            return;

        pocionSeleccionada = cual;

        ActualizarPocionEquipada(true);
    }


    // Actualiza la botella visible según el inventario.
    private void ActualizarPocionEquipada()
    {
        ActualizarPocionEquipada(false);
    }

    private void ActualizarPocionEquipada(bool forzarCambio)
    {
        if (inventarioPociones == null)
            return;

        int indice = pocionSeleccionada - 1;

        Pociones datos = inventarioPociones.ObtenerPocion(indice);
        int usos = inventarioPociones.ObtenerUsos(indice);

        // Si el hueco está vacío, eliminamos la botella.
        if (datos == null || usos <= 0)
        {
            EliminarBotella();

            hasPocion = false;
            cast.canRaycast = false;

            return;
        }

        // Si ya tenemos esa botella, solo actualizamos sus usos
        if (!forzarCambio &&pocion != null &&pocion.datosPocion == datos)
        {
            pocion.usosRestantes = usos;

            hasPocion = true;
            cast.canRaycast = isWatching;

            return;
        }

        // Eliminamos cualquier botella anterior.
        EliminarBotella();

        if (datos.prefabBotella == null)
        {
            hasPocion = false;
            cast.canRaycast = false;

            Debug.LogError(
                "La poción " + datos.nombre +
                " no tiene asignado prefabBotella."
            );

            return;
        }

        // Creamos la nueva botella en la mano.
        GameObject objetoBotella = Instantiate(datos.prefabBotella,whereMano.position,whereMano.rotation,whereMano);

        pocion = objetoBotella.GetComponent<PocionObjeto>();

        if (pocion == null)
        {
            Destroy(objetoBotella);

            hasPocion = false;
            cast.canRaycast = false;

            return;
        }

        pocion.datosPocion = datos;
        pocion.usosRestantes = usos;

        hasPocion = true;
        cast.canRaycast = isWatching;
    }


    private void EliminarBotella()
    {
        if (pocion != null)
        {
            Destroy(pocion.gameObject);
            pocion = null;
        }
    }

    private bool TienePocionEquipada()
    {
        if (inventarioPociones == null)
        {
            return false;
        }
        return inventarioPociones.ObtenerPocion(pocionSeleccionada - 1) != null;
    }

    // RECOGER UNA POCION
    public bool CanCogerPocionYObtenerPocion(Pociones nuevaPocion)
    {
        if (nuevaPocion == null ||
            inventarioPociones == null)
            return false;

        // Comprobamos qué hueco está libre.
        int huecoLibre = -1;

        for (int i = 0; i < 2; i++)
        {
            if (inventarioPociones.ObtenerPocion(i) == null)
            {
                huecoLibre = i;
                break;
            }
        }

        // Si no hay huecos, no recogemos la poción.
        if (huecoLibre == -1)
            return false;

        if (!inventarioPociones.AddPocionJugador(nuevaPocion))
            return false;

        // Equipamos la poción recién recogida.
        PocionEnUso(huecoLibre + 1);

        return true;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Maqueta"))
        {
            canF = true;
            menu.MostrarEfe();
        }

        if (other.gameObject.CompareTag("Mortero"))
        {
            canMortero = true;
            menu.MostrarEfe();
        }
        if (other.gameObject.CompareTag("Caldero"))
        {
            canUsarCaldero = true;
            menu.MostrarEfe();
        }
        if (other.gameObject.CompareTag("ArmarioItem"))
        {
            armarioItem = true;
            menu.MostrarI();
        }
        if (other.gameObject.CompareTag("ArmarioPocion"))
        {
            armarioPocion = true;
            menu.MostrarI();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Maqueta"))
        {
            canF = false;
            menu.OcultarEfe();
        }

        if (other.gameObject.CompareTag("Mortero"))
        {
            canMortero = false;
            menu.OcultarEfe();
            if (usandoMortero)
            {
                cast.canRaycastMortero = false;

                agarrandoMaza = false;
                usandoMortero = false;

                if (mortero != null)
                    mortero.CerrarMenu();
            }
        }
        if (other.gameObject.CompareTag("Caldero"))
        {
            canUsarCaldero = false;
            menu.OcultarEfe();

            if (usandoCaldero)
            {
                usandoCaldero = false;

                if (caldero != null)
                    caldero.CerrarCaldero();
            }
        }
        if (other.gameObject.CompareTag("ArmarioItem"))
        {
            armarioItem = false;
            menu.OcultarI();
        }
        if (other.gameObject.CompareTag("ArmarioPocion"))
        {
            armarioPocion = false;
            menu.OcultarI();
        }

    }
    // MOVER MAZA
    private void MoverMaza()
    {
        if (!agarrandoMaza)
            return;

        Plane plano = new Plane(zonaMovimientoMaza.transform.forward,maza.position);

        Ray ray = cast.cam.ScreenPointToRay(Input.mousePosition);

        if (plano.Raycast(ray, out float distancia) && distancia >= 0)
        {
            Vector3 punto = ray.GetPoint(distancia);

            Vector3 posicionLocal = zonaMovimientoMaza.transform.InverseTransformPoint(punto);

            Vector3 centro = zonaMovimientoMaza.center;
            Vector3 mitad = zonaMovimientoMaza.size / 2f;

            posicionLocal.x = Mathf.Clamp(posicionLocal.x,centro.x - mitad.x + margenMaza,centro.x + mitad.x - margenMaza);

            posicionLocal.y = Mathf.Clamp(posicionLocal.y, centro.y - mitad.y + margenMaza, centro.y + mitad.y - margenMaza);

            Vector3 actualLocal = zonaMovimientoMaza.transform.InverseTransformPoint(maza.position);

            posicionLocal.z = actualLocal.z;

            maza.position =zonaMovimientoMaza.transform.TransformPoint(posicionLocal);
        }
    }
}
