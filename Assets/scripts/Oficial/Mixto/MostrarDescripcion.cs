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

    public void Configurar(ItemGeneral nuevoItem, int cantidadItem)
    {
        item = nuevoItem;

        imagen.sprite = item.icon;
        nombre.text = item.itemName;
        cantidad.text = "x" + cantidadItem;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null) return;

        panelDescripcion.SetActive(true);
        textoDescripcion.text = item.description;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        panelDescripcion.SetActive(false);
    }
}