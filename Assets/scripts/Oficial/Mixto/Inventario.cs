using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

public class Inventario : MonoBehaviour
{
    public static Inventario InstanceInventario;

    [System.Serializable]
    public class SlotInventario
    {
        public ItemGeneral objeto;
        public int cantidad;
    }

    [Header("Configuracion")]
    public int maxTiposJugador = 9;
    public int maxCantidadStack = 10;

    [Header("Inventarios")]
    public List<SlotInventario> objetos = new List<SlotInventario>();
    public List<SlotInventario> objetosArmario = new List<SlotInventario>();

    [Header("Interfaz")]
    public Transform contenidoJugador;
    public Transform contenidoArmario;
    public Transform contenidoInventarioASecas;
    public GameObject botonItemPrefab;

    private bool seleccionandoParaMortero;
    private Action<ItemGeneral> accionMortero;

    private bool seleccionandoParaCaldero;
    private Action<ItemGeneral> accionCaldero;
    private void Awake()
    {
        if (InstanceInventario == null)
        {
            InstanceInventario = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (InstanceInventario != this)
            return;

        ActualizarVisuales();
    }
    //Caldero
    public void ActivarSeleccionCaldero(Action<ItemGeneral> accion)
    {
        seleccionandoParaCaldero = true;
        accionCaldero = accion;

        ActualizarVisuales();
    }

    public void DesactivarSeleccionCaldero()
    {
        seleccionandoParaCaldero = false;
        accionCaldero = null;

        ActualizarVisuales();
    }

    // Lo llama el MainMenu_UI de cada escena
    public void RegistrarUI(Transform jugador, Transform armario, Transform asecas)
    {
        contenidoJugador = jugador;
        contenidoArmario = armario;
        contenidoInventarioASecas = asecas;

        // Al cambiar de escena se cancela cualquier selección de mortero pendiente
        seleccionandoParaMortero = false;
        accionMortero = null;

        ActualizarVisuales();
    }

    // COMPROBAR SI CABE UN TIPO NUEVO
    public bool PuedeAnadir(ItemGeneral item)
    {
        if (item == null)
            return false;

        foreach (SlotInventario slot in objetos)
        {
            if (slot.objeto == item)
                return true;
        }

        HashSet<ItemGeneral> tipos = new HashSet<ItemGeneral>();

        foreach (SlotInventario slot in objetos)
        {
            if (slot.objeto != null && slot.cantidad > 0)
                tipos.Add(slot.objeto);
        }

        return tipos.Count < maxTiposJugador;
    }

    // AÑADIR AL JUGADOR
    public bool AddItem(ItemGeneral item, int cantidad)
    {
        if (item == null || cantidad <= 0)
            return false;

        if (!PuedeAnadir(item))
            return false;

        int restante = cantidad;

        foreach (SlotInventario slot in objetos)
        {
            if (slot.objeto != item)
                continue;

            int espacio = maxCantidadStack - slot.cantidad;
            int añadir = Mathf.Min(espacio, restante);

            slot.cantidad += añadir;
            restante -= añadir;

            if (restante <= 0)
                break;
        }

        while (restante > 0)
        {
            int añadir = Mathf.Min(maxCantidadStack, restante);

            objetos.Add(new SlotInventario
            {
                objeto = item,
                cantidad = añadir
            });

            restante -= añadir;
        }

        ActualizarVisuales();
        return true;
    }

    // RETIRAR DEL JUGADOR
    public bool RemoveItem(ItemGeneral item, int cantidad)
    {
        if (item == null || cantidad <= 0)
            return false;

        int total = 0;

        foreach (SlotInventario slot in objetos)
        {
            if (slot.objeto == item)
            {
                total += slot.cantidad;
            }
        }

        if (total < cantidad)
            return false;

        int restante = cantidad;

        for (int i = objetos.Count - 1; i >= 0; i--)
        {
            SlotInventario slot = objetos[i];

            if (slot.objeto != item)
                continue;

            int quitar = Mathf.Min(slot.cantidad, restante);

            slot.cantidad -= quitar;
            restante -= quitar;

            if (slot.cantidad <= 0)
                objetos.RemoveAt(i);

            if (restante <= 0)
                break;
        }

        ActualizarVisuales();
        return true;
    }

    // ARMARIO
    public void AddItemArmario(ItemGeneral item, int cantidad)
    {
        if (item == null || cantidad <= 0)
            return;

        int restante = cantidad;

        foreach (SlotInventario slot in objetosArmario)
        {
            if (slot.objeto != item)
                continue;

            int espacio = maxCantidadStack - slot.cantidad;
            int añadir = Mathf.Min(espacio, restante);

            slot.cantidad += añadir;
            restante -= añadir;

            if (restante <= 0)
                break;
        }

        while (restante > 0)
        {
            int añadir = Mathf.Min(maxCantidadStack, restante);

            objetosArmario.Add(new SlotInventario
            {
                objeto = item,
                cantidad = añadir
            });

            restante -= añadir;
        }

        ActualizarVisuales();
    }

    public bool RemoveItemArmario(ItemGeneral item, int cantidad)
    {
        if (item == null || cantidad <= 0)
            return false;

        int total = 0;

        foreach (SlotInventario slot in objetosArmario)
        {
            if (slot.objeto == item)
                total += slot.cantidad;
        }

        if (total < cantidad)
            return false;

        int restante = cantidad;

        for (int i = objetosArmario.Count - 1; i >= 0; i--)
        {
            SlotInventario slot = objetosArmario[i];

            if (slot.objeto != item)
                continue;

            int quitar = Mathf.Min(slot.cantidad, restante);

            slot.cantidad -= quitar;
            restante -= quitar;

            if (slot.cantidad <= 0)
                objetosArmario.RemoveAt(i);

            if (restante <= 0)
                break;
        }

        ActualizarVisuales();
        return true;
    }

    // TRANSFERENCIAS ARMARIO / JUGADOR
    public void PasarAlJugador(ItemGeneral item)
    {
        if (!PuedeAnadir(item))
            return;

        if (!RemoveItemArmario(item, 1))
            return;

        AddItem(item, 1);
    }

    public void PasarAlArmario(ItemGeneral item)
    {
        if (!RemoveItem(item, 1))
            return;

        AddItemArmario(item, 1);
    }

    // MODO MORTERO
    public void ActivarSeleccionMortero(Action<ItemGeneral> accion)
    {
        seleccionandoParaMortero = true;
        accionMortero = accion;

        ActualizarVisuales();
    }

    public void DesactivarSeleccionMortero()
    {
        seleccionandoParaMortero = false;
        accionMortero = null;

        ActualizarVisuales();
    }

    // INTERFAZ
    public void ActualizarVisuales()
    {
        ActualizarListaJugador();
        ActualizarListaArmario();
        ActualizarListaASecas();
    }

    private void ActualizarListaASecas()
    {
        if (contenidoInventarioASecas == null)
            return;

        foreach (Transform hijo in contenidoInventarioASecas)
            Destroy(hijo.gameObject);

        foreach (SlotInventario slot in objetos)
            CrearVisual(slot, contenidoInventarioASecas);
    }

    private void ActualizarListaJugador()
    {
        if (contenidoJugador == null)
            return;

        foreach (Transform hijo in contenidoJugador)
            Destroy(hijo.gameObject);

        foreach (SlotInventario slot in objetos)
            CrearBoton(slot, contenidoJugador, true);
    }

    private void ActualizarListaArmario()
    {
        if (contenidoArmario == null)
            return;

        foreach (Transform hijo in contenidoArmario)
            Destroy(hijo.gameObject);

        foreach (SlotInventario slot in objetosArmario)
            CrearBoton(slot, contenidoArmario, false);
    }

    private void CrearBoton(SlotInventario slot, Transform contenido, bool esJugador)
    {
        GameObject boton = Instantiate(botonItemPrefab, contenido);

        MostrarDescripcion descripcion = boton.GetComponent<MostrarDescripcion>();

        if (descripcion != null)
        {
            descripcion.Configurar(slot.objeto, slot.cantidad);
        }

        Button botonUI = boton.GetComponent<Button>();
        botonUI.onClick.AddListener(() =>
        {
            if (esJugador)
            {
                if (seleccionandoParaCaldero)
                {
                    accionCaldero?.Invoke(slot.objeto);
                }
                else if (seleccionandoParaMortero)
                {
                    accionMortero?.Invoke(slot.objeto);
                }  
                else
                {
                    PasarAlArmario(slot.objeto);
                }  
            }
            else
            {
                PasarAlJugador(slot.objeto);
            }
        });
    }

    private void CrearVisual(SlotInventario slot, Transform contenido)
    {
        GameObject elemento = Instantiate(botonItemPrefab, contenido);

        MostrarDescripcion descripcion = elemento.GetComponent<MostrarDescripcion>();

        if (descripcion != null)
        {
            descripcion.Configurar(slot.objeto, slot.cantidad);
        }
    }

    // INGREDIENTES
    public List<SlotInventario> ObtenerIngredientes()
    {
        List<SlotInventario> resultado = new List<SlotInventario>();

        foreach (SlotInventario slot in objetos)
        {
            if (slot.objeto != null && slot.cantidad > 0)
                resultado.Add(slot);
        }

        return resultado;
    }

    public void ReiniciarInventario()
    {
        objetos.Clear();
        objetosArmario.Clear();

        // Cancelar selecciones pendientes
        seleccionandoParaMortero = false;
        accionMortero = null;

        seleccionandoParaCaldero = false;
        accionCaldero = null;

        // Actualizar las interfaces
        ActualizarVisuales();
    }
}
