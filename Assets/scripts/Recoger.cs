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

    public void RecogerItem()
    {
        if (itemsDisponibles.Count <= 0)
            return;

        ItemGeneral item = itemsDisponibles[0];

        if (Inventario.InstanceInventario.AddItem(item, 1))
        {
            itemsDisponibles.RemoveAt(0);

            if (modelosItems.Count > 0)
            {
                Destroy(modelosItems[0]);
                modelosItems.RemoveAt(0);
            }
        }
        else
        {
            if (texto != null)
                texto.MostrarMensaje();
        }
    }
}