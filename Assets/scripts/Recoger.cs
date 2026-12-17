using UnityEngine;
using System.Collections.Generic;

public class Recoger : MonoBehaviour
{
    [Header("Objetos que puede dar")]
    public List<ItemGeneral> itemsDisponibles = new List<ItemGeneral>();

    [Header("Modelos de los objetos")]
    public List<GameObject> modelosItems = new List<GameObject>();

    [Header("Interaccion")]
    public MostrarTexto texto;

    private bool jugadorCerca;
    public MainMenu_UI menu;
    private InputSystem_Actions input;

    [Header("Recogida del río")]
    public ObjetoAfectado estadoRio;
    public ItemGeneral agua;
    public ItemGeneral hielo;
    private void Awake()
    {
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Update()
    {
        if (jugadorCerca && input.Player.Interact.WasPressedThisFrame())
        {
            RecogerItem();
        }
    }

    public void RecogerItem()
    {
        ItemGeneral item;

        // Si es un río, decidimos qué recoger según su estado
        if (estadoRio != null)
        {
            item = estadoRio.estaCongelado ? hielo : agua;

            if (Inventario.InstanceInventario.AddItem(item, 1))
            {
                texto.MostrarMensaje2(item.itemName);
                Debug.Log("Has recogido: " + item.itemName);
            }
            else
            {
                if (texto != null)
                    texto.MostrarMensaje();
            }
            return;
        }

        //No hay más objetos disponibles para recoger
        if (itemsDisponibles.Count <= 0)
        {
            return;
        }

        item = itemsDisponibles[0];

        if (Inventario.InstanceInventario.AddItem(item, 1))
        {
            itemsDisponibles.RemoveAt(0);
            texto.MostrarMensaje2(item.itemName);
            if (modelosItems.Count > 0)
            {
                Destroy(modelosItems[0]);
                modelosItems.RemoveAt(0);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            jugadorCerca = true;
            menu.MostrarEfe();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            jugadorCerca = false;
            menu.OcultarEfe();
        }
    }
}