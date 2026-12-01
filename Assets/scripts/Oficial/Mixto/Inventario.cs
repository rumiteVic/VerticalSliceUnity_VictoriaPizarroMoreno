using UnityEngine;
using System.Collections.Generic;

public class Inventario : MonoBehaviour
{
    public static Inventario InstanceInventario;

    public class SlotInventario
    {
        public ItemGeneral objeto;
        public Pociones pocion;
        public int cantidad;
    }
    public ItemGeneral raiz;
    public List<SlotInventario> objetos = new List<SlotInventario>();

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
        AddItem(raiz, 10);
    }

    //Añadir ingredientes y objetos al inventario

    public bool AddItem(ItemGeneral newObject, int cantidad)
    {
        if(newObject == null || cantidad <= 0)
        {
            return false;
        }
        SlotInventario slot = objetos.Find(x => x.objeto == newObject && x.pocion == null);

        if(slot != null)
        {
            slot.cantidad += cantidad;
            return true;
        }
        objetos.Add(new SlotInventario
        {
            objeto = newObject,
            cantidad = cantidad
        });
        return true;
    }

    public bool AddPotions(Pociones newPotion, int cantidad)
    {
        if(newPotion == null || cantidad <= 0)
        {
            return false;
        }
        SlotInventario slot = objetos.Find(x => x.pocion == newPotion && x.objeto == null);

        if(slot != null )
        {
            slot.cantidad += cantidad;
            return true;
        }
        objetos.Add(new SlotInventario
        {
            pocion = newPotion,
            cantidad = cantidad
        });

        return true;
    }

    public bool RemoveItem(ItemGeneral objeto, int cantidad)
    {
        SlotInventario slot = objetos.Find(x => x.objeto == objeto && x.pocion == null);
        if(slot == null || cantidad <= 0 || slot.cantidad < cantidad)
        {
            return false;
        }
        slot.cantidad -= cantidad;
        if(slot.cantidad == 0)
        {
            objetos.Remove(slot);
        }
        return true;
    }
    public bool RemovePotion(Pociones pocion, int cantidad)
    {
        SlotInventario slot = objetos.Find(x => x.pocion == pocion && x.objeto == null);

        if(slot == null || cantidad <= 0 || slot.cantidad < cantidad)
        {
            return false;
        }
        slot.cantidad -= cantidad;
        if(slot.cantidad == 0)
        {
            objetos.Remove(slot);
        }
        return true;
    }

    public List<SlotInventario> ObtenerIngredientes()
    {
        return objetos.FindAll(x => x.objeto != null && x.cantidad > 0);
    }

}
