
using UnityEngine;
using TMPro;

public class Mortero : MonoBehaviour
{

    [Header("Mortero fisico")]
    public Transform puntoObjeto;
    public TMP_Text textoContenido;

    private Inventario inventario;

    private ItemGeneral objetoEnMortero;

    private GameObject objetoVisual;

    public BoxCollider caja;

    public MainMenu_UI menu;

    public FirstPersonMover player;
    private void Start()
    {
        caja = GetComponent<BoxCollider>();

        inventario = Inventario.InstanceInventario;
    }

    // ABRIR MENU
    public void AbrirMenu()
    {
        if (inventario == null)
            inventario = Inventario.InstanceInventario;

        inventario.ActivarSeleccionMortero(AñadirAlMortero);
        menu.AbrirMortero();
        menu.OcultarEfe();
    }

    // AÑADIR INGREDIENTE AL MORTERO
    public void AñadirAlMortero(ItemGeneral item)
    {
        if (objetoEnMortero != null || item == null) return;

        if (item.prefab == null) return;

        // Quitar una unidad del inventario del jugador.
        if (!inventario.RemoveItem(item, 1)) return;

        objetoEnMortero = item;

        objetoVisual = Instantiate(
            objetoEnMortero.prefab,
            puntoObjeto.position,
            puntoObjeto.rotation,
            puntoObjeto
        );

        textoContenido.text = objetoEnMortero.itemName;
    }
    
    // RETIRAR INGREDIENTE
    public void QuitarDelMortero()
    {
        if (objetoEnMortero == null) return;

        // Comprobar que puede volver al jugador.
        if (!inventario.PuedeAnadir(objetoEnMortero))
        {
            Debug.Log("No hay espacio para este tipo de ingrediente.");
            return;
        }

        // Devolver al inventario del jugador.
        if (!inventario.AddItem(objetoEnMortero, 1)) return;

        if (objetoVisual != null)
            Destroy(objetoVisual);

        objetoVisual = null;
        objetoEnMortero = null;

        textoContenido.text = "Vacío";
    }

    // CERRAR MENU
    public void CerrarMenu()
    {

        if (inventario != null)
            inventario.DesactivarSeleccionMortero();

        if (menu != null)
            menu.CerrarTodoInventario();
    }

    // TRANSFORMAR INGREDIENTE
    public void TransformIngrediente()
    {
        if (objetoEnMortero == null) return;

        ItemGeneral resultado = objetoEnMortero.morteroResult;

        if (resultado == null || resultado.prefab == null)
        {
            Debug.Log("No hay resultado válido de transformación.");
            return;
        }

        if (objetoVisual != null) Destroy(objetoVisual);

        objetoEnMortero = resultado;

        objetoVisual = Instantiate(
            objetoEnMortero.prefab,
            puntoObjeto.position,
            puntoObjeto.rotation,
            puntoObjeto
        );

        textoContenido.text = objetoEnMortero.itemName;
    }
}
