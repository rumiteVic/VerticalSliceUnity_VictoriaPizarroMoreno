using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.UI;

public class InventarioPociones : MonoBehaviour
{
    public static InventarioPociones Instance;

    [System.Serializable]
    public class PocionGuardada
    {
        public Pociones datos;
        public int usosRestantes;
        public int cantidad;

        public PocionGuardada(Pociones datos, int usos)
        {
            this.datos = datos;
            usosRestantes = usos;
            cantidad = 1;
        }
    }

    [Header("INVENTARIO DEL ARMARIO")]
    public List<PocionGuardada> pocionesArmario = new List<PocionGuardada>();

    [Header("INVENTARIO DEL JUGADOR - 2 HUECOS")]
    public PocionGuardada[] pocionesJugador = new PocionGuardada[2];

    [Header("INTERFAZ")]
    public Transform contenidoArmario;
    public Transform contenidoJugador;
    public GameObject botonPocionPrefab;

    public event Action OnJugadorCambiado;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ActualizarVisuales();
    }

    // COMPROBAR HUECOS VACÍOS
    private bool HuecoVacio(int i)
    {
        return pocionesJugador[i] == null || pocionesJugador[i].datos == null;
    }

    // REGISTRAR INTERFAZ DE CADA ESCENA
    public void RegistrarUI(Transform jugador, Transform armario)
    {
        contenidoJugador = jugador;
        contenidoArmario = armario;

        ActualizarVisuales();
    }

    // ARMARIO
    public void AddPocionArmario(Pociones datos, int usos)
    {
        if (datos == null || usos <= 0)
            return;

        foreach (PocionGuardada slot in pocionesArmario)
        {
            if (slot.datos == datos &&
                slot.usosRestantes == usos)
            {
                slot.cantidad++;
                ActualizarVisuales();
                return;
            }
        }

        pocionesArmario.Add(new PocionGuardada(datos, usos));

        ActualizarVisuales();
    }

    // JUGADOR
    public bool AddPocionJugador(Pociones datos)
    {
        if (datos == null)
            return false;

        for (int i = 0; i < 2; i++)
        {
            if (HuecoVacio(i))
            {
                pocionesJugador[i] =
                    new PocionGuardada(datos, datos.usosTotales);

                OnJugadorCambiado?.Invoke();
                ActualizarVisuales();
                return true;
            }
        }

        return false;
    }

    // ARMARIO -> JUGADOR
    public bool PasarAlJugador(int indiceArmario)
    {
        if (indiceArmario < 0 ||
            indiceArmario >= pocionesArmario.Count)
            return false;

        int huecoLibre = -1;

        for (int i = 0; i < 2; i++)
        {
            if (HuecoVacio(i))
            {
                huecoLibre = i;
                break;
            }
        }

        if (huecoLibre == -1)
            return false;

        PocionGuardada grupo = pocionesArmario[indiceArmario];

        pocionesJugador[huecoLibre] = new PocionGuardada(grupo.datos, grupo.usosRestantes);

        grupo.cantidad--;

        if (grupo.cantidad <= 0)
        {
            pocionesArmario.RemoveAt(indiceArmario);
        }

        OnJugadorCambiado?.Invoke();
        ActualizarVisuales();

        return true;
    }

    // JUGADOR -> ARMARIO
    public bool PasarAlArmario(int indiceJugador)
    {
        if (indiceJugador < 0 || indiceJugador >= 2)
            return false;

        if (HuecoVacio(indiceJugador))
            return false;

        PocionGuardada pocion = pocionesJugador[indiceJugador];

        AddPocionArmario(pocion.datos, pocion.usosRestantes);

        pocionesJugador[indiceJugador] = null;

        OnJugadorCambiado?.Invoke();
        ActualizarVisuales();

        return true;
    }

    // GASTAR USOS
    public void GastarUso(int indice)
    {
        if (indice < 0 || indice >= 2 || HuecoVacio(indice))
            return;

        PocionGuardada pocion = pocionesJugador[indice];

        pocion.usosRestantes--;

        if (pocion.usosRestantes <= 0)
            pocionesJugador[indice] = null;

        OnJugadorCambiado?.Invoke();
        ActualizarVisuales();
    }

    // CONSULTAR INVENTARIO DEL JUGADOR
    public Pociones ObtenerPocion(int indice)
    {
        if (indice < 0 || indice >= 2 || HuecoVacio(indice))
            return null;

        return pocionesJugador[indice].datos;
    }

    public int ObtenerUsos(int indice)
    {
        if (indice < 0 || indice >= 2 || HuecoVacio(indice))
            return 0;

        return pocionesJugador[indice].usosRestantes;
    }

    public bool TieneHuecoLibre()
    {
        return HuecoVacio(0) || HuecoVacio(1);
    }

    // INTERFAZ
    public void ActualizarVisuales()
    {
        ActualizarListaJugador();
        ActualizarListaArmario();
    }

    // CREAR LISTA DEL JUGADOR
    private void ActualizarListaJugador()
    {
        if (contenidoJugador == null)
            return;

        foreach (Transform hijo in contenidoJugador)
            Destroy(hijo.gameObject);

        for (int i = 0; i < 2; i++)
        {
            if (!HuecoVacio(i))
                CrearBotonJugador(i);
        }
    }

    // CREAR LISTA DEL ARMARIO
    private void ActualizarListaArmario()
    {
        if (contenidoArmario == null)
            return;

        foreach (Transform hijo in contenidoArmario)
            Destroy(hijo.gameObject);

        for (int i = 0; i < pocionesArmario.Count; i++)
        {
            CrearBotonArmario(i);
        }
    }

    // BOTÓN DE POCIÓN DEL JUGADOR
    private void CrearBotonJugador(int indice)
    {
        PocionGuardada pocion = pocionesJugador[indice];

        GameObject boton = Instantiate(botonPocionPrefab, contenidoJugador);

        MostrarDescripcion descripcion = boton.GetComponent<MostrarDescripcion>();

        if (descripcion != null)
        {
            descripcion.Configurar(pocion.datos, pocion.usosRestantes);
        }
        Button botonUI = boton.GetComponent<Button>();

        if (botonUI != null)
        {
            botonUI.onClick.AddListener(() =>
            {
                PasarAlArmario(indice);
            });
        }
    }

    // BOTÓN DE POCIÓN DEL ARMARIO
    private void CrearBotonArmario(int indice)
    {
        PocionGuardada pocion = pocionesArmario[indice];

        GameObject boton = Instantiate(botonPocionPrefab,contenidoArmario);

        MostrarDescripcion descripcion = boton.GetComponent<MostrarDescripcion>();

        if (descripcion != null)
        {
            descripcion.Configurar(pocion.datos, pocion.cantidad);
        }
        Button botonUI = boton.GetComponent<Button>();

        if (botonUI != null)
        {
            botonUI.onClick.AddListener(() =>
            {
                PasarAlJugador(indice);
            });
        }
    }
    public void ReiniciarInventario()
    {
        // Vaciar armario
        pocionesArmario.Clear();

        // Vaciar los dos huecos del jugador
        for (int i = 0; i < pocionesJugador.Length; i++)
        {
            pocionesJugador[i] = null;
        }

        // Avisar a los sistemas que escuchan cambios
        OnJugadorCambiado?.Invoke();

        // Actualizar interfaz
        ActualizarVisuales();
    }
}
