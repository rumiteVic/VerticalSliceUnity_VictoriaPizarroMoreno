using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Caldero : MonoBehaviour
{
    [Header("Ingredientes")]
    public List<ItemGeneral> ingredientesCaldero = new List<ItemGeneral>();
    public int maxIngredientes = 5;
    public int minIngredientes = 1;

    [Header("Recetas")]
    public List<RecetaPocion> recetas;

    [Header("Interfaz")]
    public Transform contenidoIngredientes;
    public GameObject prefabIngrediente;
    public Button botonConfirmar;
    public Button botonRecoger;
    public TMP_Text textoEstado;

    [Header("Coccion")]
    public float tiempoCoccion = 5f;

    private bool confirmado;
    private bool calentando;
    private bool pocionLista;
    private bool minijuegoActivo;
    private Pociones resultado;

    private Inventario inventario;
    private InventarioPociones inventarioPociones;
    public MainMenu_UI menu;
    public MiniJuego miniJuego;
    [Header("Explosion")]
    public GameObject prefabExplosion;
    public Transform puntoExplosion;
    private bool Bloqueado => confirmado || calentando || pocionLista || minijuegoActivo;

    private void Start()
    {
        inventario = Inventario.InstanceInventario;
        inventarioPociones = InventarioPociones.Instance;

        botonRecoger.interactable = false;
        ActualizarInterfaz();
    }
    public void IniciarCoccion()
{
    if (confirmado && !calentando && !pocionLista)
        StartCoroutine(Calentar());
}

    // ABRIR CALDERO
    public void AbrirCaldero()
    {
        Tutorial.Instance.MostrarUnaVez("caldero", "¡Es hora de experimentar! Combina diferentes ingredientes para descubrir nuevas recetas y crear pociones.");
        if (inventario == null)
        {
            inventario = Inventario.InstanceInventario;
        }
            
        if (inventarioPociones == null)
        {
            inventarioPociones = InventarioPociones.Instance;
        }

        inventario.ActivarSeleccionCaldero(AñadirIngrediente);
        menu.AbrirCosaPocion();

        if (!Bloqueado)
        {
            textoEstado.text = "Añade de 1 a " + maxIngredientes + " ingredientes";
        }
        ActualizarInterfaz();
    }

    // AÑADIR (desde el inventario del jugador)
    public void AñadirIngrediente(ItemGeneral item)
    {
        if (Bloqueado || item == null)
            return;

        if (ingredientesCaldero.Count >= maxIngredientes)
        {
            textoEstado.text = "El caldero está lleno";
            return;
        }

        if (inventario.RemoveItem(item, 1))
        {
            ingredientesCaldero.Add(item);
            ActualizarInterfaz();
        }
    }

    // QUITAR (devuelve 1 unidad al jugador)
    public void QuitarIngrediente(ItemGeneral item)
    {
        if (Bloqueado || item == null)
            return;

        int indice = ingredientesCaldero.LastIndexOf(item);
        if (indice == -1)
            return;

        if (!inventario.PuedeAnadir(item))
        {
            textoEstado.text = "No hay espacio para este tipo de ingrediente";
            return;
        }

        if (inventario.AddItem(item, 1))
        {
            ingredientesCaldero.RemoveAt(indice);
            ActualizarInterfaz();
        }
    }

    // CONFIRMAR
    public void ConfirmarIngredientes()
    {
        if (confirmado || minijuegoActivo ||
            ingredientesCaldero.Count < minIngredientes)
            return;

        minijuegoActivo = true;
        ActualizarInterfaz();

        miniJuego.Iniciar(RecibirResultadoMinijuego);
    }

    private void RecibirResultadoMinijuego(bool exito)
    {
        minijuegoActivo = false;

        if (exito)
        {
            confirmado = true;
            textoEstado.text =
                "¡Perfecto! Pulsa C para calentar el caldero.";
        }
        else
        {
            textoEstado.text =
                "Has fallado. Puedes volver a intentarlo.";
        }

        ActualizarInterfaz();
    }

    // CALENTAR
    private IEnumerator Calentar()
    {
        calentando = true;
        textoEstado.text = "Cocinando...";
        ActualizarInterfaz();

        yield return new WaitForSeconds(tiempoCoccion);

        calentando = false;
        ComprobarReceta();
    }

    // COMPROBAR RECETA
    private void ComprobarReceta()
    {
        foreach (RecetaPocion receta in recetas)
        {
            if (ComprobarIngredientes(ingredientesCaldero, receta.ingredientes))
            {
                resultado = receta.resultado;
                pocionLista = true;

                textoEstado.text = "¡Has preparado: " + resultado.nombre + "!";
                botonRecoger.interactable = true;

                ActualizarInterfaz();
                return;
            }
        }

        textoEstado.text = "La mezcla no ha producido ninguna poción";

        ingredientesCaldero.Clear();
        ReiniciarCaldero();
        Explotar();
    }

    // COMPARAR INGREDIENTES SIN IMPORTAR EL ORDEN
    private bool ComprobarIngredientes(List<ItemGeneral> introducidos, List<ItemGeneral> receta)
    {
        if (introducidos.Count != receta.Count)
            return false;

        List<ItemGeneral> copia = new List<ItemGeneral>(receta);

        foreach (ItemGeneral item in introducidos)
        {
            int indice = copia.IndexOf(item);
            if (indice == -1)
                return false;

            copia.RemoveAt(indice);
        }

        return copia.Count == 0;
    }

    // RECOGER POCION
    public void RecogerPocion()
    {
        if (!pocionLista || resultado == null)
            return;

        if (inventarioPociones.AddPocionJugador(resultado))
        {
            ingredientesCaldero.Clear();   // los ingredientes se consumen
            ReiniciarCaldero();
            textoEstado.text = "Poción recogida";
            Tutorial.Instance.MostrarUnaVez("crearPocion", "¡You did it! You've made your first potion. There are more potions to do!");
        }
        else
        {
            textoEstado.text = "No tienes huecos libres para pociones";
        }
    }

    // DEVOLVER INGREDIENTES AL JUGADOR
    private void DevolverIngredientes()
    {
        List<ItemGeneral> noCabe = new List<ItemGeneral>();

        foreach (ItemGeneral item in ingredientesCaldero)
        {
            if (!inventario.AddItem(item, 1))
                noCabe.Add(item);
        }

        // Lo que no cabe se queda en el caldero para no perderlo
        ingredientesCaldero.Clear();
        ingredientesCaldero.AddRange(noCabe);
    }

    // REINICIAR (no toca la selección del inventario)
    private void ReiniciarCaldero()
    {
        confirmado = false;
        calentando = false;
        pocionLista = false;
        resultado = null;
        minijuegoActivo = false;
        botonRecoger.interactable = false;

        ActualizarInterfaz();
    }

    // INTERFAZ, al estilo armario/inventario
    private void ActualizarInterfaz()
    {
        foreach (Transform hijo in contenidoIngredientes)
            Destroy(hijo.gameObject);

        // Agrupar por tipo manteniendo el orden de entrada
        List<ItemGeneral> tipos = new List<ItemGeneral>();
        Dictionary<ItemGeneral, int> cantidades = new Dictionary<ItemGeneral, int>();

        foreach (ItemGeneral item in ingredientesCaldero)
        {
            if (cantidades.ContainsKey(item))
                cantidades[item]++;
            else
            {
                cantidades[item] = 1;
                tipos.Add(item);
            }
        }

        foreach (ItemGeneral tipo in tipos)
        {
            ItemGeneral item = tipo;

            GameObject elemento = Instantiate(prefabIngrediente, contenidoIngredientes);

            MostrarDescripcion descripcion = elemento.GetComponent<MostrarDescripcion>();
            if (descripcion != null)
                descripcion.Configurar(item, cantidades[item]);

            Button boton = elemento.GetComponent<Button>();
            if (boton != null)
            {
                boton.interactable = !Bloqueado;
                boton.onClick.AddListener(() => QuitarIngrediente(item));
            }
        }

        if (botonConfirmar != null)
            botonConfirmar.interactable =
                ingredientesCaldero.Count >= minIngredientes && !Bloqueado;

    }

    // CERRAR CALDERO
    public void CerrarCaldero()
    {
        // Si hay cocción en marcha o poción lista, no tocamos los ingredientes
        if (!calentando && !pocionLista)
        {
            DevolverIngredientes();
            ReiniciarCaldero();
        }

        inventario.DesactivarSeleccionCaldero();
        menu.CerrarTodoInventario();
    }

    void Explotar()
    {
        GameObject fx = Instantiate(prefabExplosion, puntoExplosion.transform.position, puntoExplosion.transform.rotation);
        Destroy(fx, 5f);
    }
}
