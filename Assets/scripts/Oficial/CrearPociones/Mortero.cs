using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Mortero : MonoBehaviour
{
    [Header("Menu")]
    public GameObject panelMortero;
    public Transform listaIngredientes;
    public GameObject botonIngredientePrefab;

    [Header("Mortero fisico")]
    public Transform puntoObjeto;
    public TMP_Text textoContenido;

    private Inventario inventario;

    private ItemGeneral objetoSeleccionado;
    private ItemGeneral objetoEnMortero;

    private GameObject objetoVisual;


    public BoxCollider caja;

    public MainMenu_UI menu;

    private void Start()
    {
        caja = GetComponent<BoxCollider>();
        inventario = Inventario.InstanceInventario;

        panelMortero.SetActive(false);
    }


    // ABRIR MENU
    public void AbrirMenu()
    {
        panelMortero.SetActive(true);
        menu.CerrarTodo();

        objetoSeleccionado = null;

        ActualizarLista();
    }


    // ACTUALIZAR INVENTARIO VISUAL
    public void ActualizarLista()
    {
        foreach (Transform hijo in listaIngredientes)
        {
            Destroy(hijo.gameObject);
        }

        foreach (Inventario.SlotInventario slot in inventario.ObtenerIngredientes())
        {
            ItemGeneral item = slot.objeto;

            GameObject boton = Instantiate(
                botonIngredientePrefab,
                listaIngredientes
            );
            MostrarDescripcion descripcion = boton.GetComponent<MostrarDescripcion>();

            descripcion.Configurar(item, slot.cantidad);



            Button botonUI = boton.GetComponent<Button>();

            botonUI.onClick.AddListener(() =>
            {
                objetoSeleccionado = item; 
                AñadirAlMortero();
            });
        }
    }

    // AÑADIR INGREDIENTE AL MORTERO
    public void AñadirAlMortero()
    {
        if (objetoEnMortero != null || objetoSeleccionado == null)
            return;

        if (objetoSeleccionado.prefab == null)
            return;

        if (!inventario.RemoveItem(objetoSeleccionado, 1))
            return;

        objetoEnMortero = objetoSeleccionado;

        objetoVisual = Instantiate(
            objetoEnMortero.prefab,
            puntoObjeto.position,
            puntoObjeto.rotation,
            puntoObjeto
        );

        textoContenido.text = objetoEnMortero.itemName;

        ActualizarLista();
    }


    // MOSTRAR OPCION DE QUITAR
    public void MostrarOpcionQuitar()
    {
        if (objetoEnMortero == null)
            return;

        panelMortero.SetActive(true);

    }


    // RETIRAR INGREDIENTE
    public void QuitarDelMortero()
    {
        if (objetoEnMortero == null)
            return;

        inventario.AddItem(objetoEnMortero, 1);

        Destroy(objetoVisual);

        objetoVisual = null;
        objetoEnMortero = null;

        textoContenido.text = "Vacío";


        ActualizarLista();
    }


    // CERRAR MENU
    public void CerrarMenu()
    {
        panelMortero.SetActive(false);
        objetoSeleccionado = null;
        menu.ReturnToGame();
    }

    public void TransformIngrediente()
    {
        if (objetoEnMortero == null) return;

        ItemGeneral resultado = objetoEnMortero.morteroResult;
        if(resultado == null)
        {
            Debug.Log("Nope");
            return;
        }

        if(objetoVisual != null)
        {
            Destroy(objetoVisual);
        }

        objetoEnMortero = resultado;
        objetoVisual = Instantiate(objetoEnMortero.prefab, puntoObjeto.position, puntoObjeto.rotation, puntoObjeto);
        textoContenido.text = objetoEnMortero.itemName;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player")){
            FirstPersonMover player = other.GetComponent<FirstPersonMover>();
            if (player != null)
            {
                if (player.usandoMortero)
                {
                    AbrirMenu();
                }
            }
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            CerrarMenu();
        }
    }
}
