
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class MostrarDescripcion : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public GameObject panelDescripcion;
    public TMP_Text textoDescripcion;

    public Image imagen;
    public TMP_Text nombre;
    public TMP_Text cantidad;

    private ItemGeneral item;
    private Pociones pocion;

    // CONFIGURAR ITEM
    public void Configurar(ItemGeneral nuevoItem, int cantidadItem)
    {
        item = nuevoItem;
        pocion = null;

        imagen.sprite = item.icon;
        nombre.text = item.itemName;
        cantidad.text = "x" + cantidadItem;
    }

    // CONFIGURAR POCIÓN
    public void Configurar(Pociones nuevaPocion, int cantidadPocion)
    {
        pocion = nuevaPocion;
        item = null;
        imagen.sprite = null;

        nombre.text = pocion.nombre;
        cantidad.text = "x" + cantidadPocion;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null && pocion == null)
            return;

        panelDescripcion.SetActive(true);

        if (item != null)
            textoDescripcion.text = item.description;
        else
            textoDescripcion.text = pocion.description;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        panelDescripcion.SetActive(false);
    }
}
