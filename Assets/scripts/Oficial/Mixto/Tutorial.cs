
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Tutorial : MonoBehaviour
{
    public static Tutorial Instance;

    public GameObject panelMensaje;
    public TMP_Text textoMensaje;

    public float duracionMensaje = 8f;

    // Cola de mensajes pendientes
    private Queue<string> colaMensajes = new Queue<string>();

    private Coroutine corrutinaMensajes;
    private bool mostrandoMensaje = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        panelMensaje.SetActive(false);

        MostrarUnaVez(
            "bienvenida",
            "¡Welcome alquimist! Explore your studio and discover the secrets it hides. Use WASD to move and the mouse to look around."
        );
    }

    // Comprobar si un mensaje ya se ha mostrado
    public bool YaSeMostro(string id)
    {
        return PlayerPrefs.GetInt("Tutorial_" + id, 0) == 1;
    }

    // Añadir mensaje si todavía no se ha mostrado
    public void MostrarUnaVez(string id, string mensaje)
    {
        string clave = "Tutorial_" + id;

        if (YaSeMostro(id))
            return;

        PlayerPrefs.SetInt(clave, 1);
        PlayerPrefs.Save();

        AñadirMensaje(mensaje);
    }

    // Añadir un mensaje a la cola
    public void AñadirMensaje(string mensaje)
    {
        colaMensajes.Enqueue(mensaje);

        // Si no hay mensajes mostrándose, empezar
        if (!mostrandoMensaje)
        {
            corrutinaMensajes = StartCoroutine(MostrarCola());
        }
    }

    // Mostrar los mensajes uno detrás de otro
    IEnumerator MostrarCola()
    {
        mostrandoMensaje = true;

        while (colaMensajes.Count > 0)
        {
            string mensajeActual = colaMensajes.Dequeue();

            textoMensaje.text = mensajeActual;
            panelMensaje.SetActive(true);

            yield return new WaitForSeconds(duracionMensaje);
        }

        panelMensaje.SetActive(false);
        mostrandoMensaje = false;
        corrutinaMensajes = null;
    }

    // Reiniciar todos los mensajes
    public void ReiniciarTutorial()
    {
        PlayerPrefs.DeleteKey("Tutorial_bienvenida");
        PlayerPrefs.DeleteKey("Tutorial_maqueta");
        PlayerPrefs.DeleteKey("Tutorial_mortero");
        PlayerPrefs.DeleteKey("Tutorial_caldero");
        PlayerPrefs.DeleteKey("Tutorial_salirEstudio");
        PlayerPrefs.DeleteKey("Tutorial_crearPocion");
        PlayerPrefs.DeleteKey("Tutorial_usarPocion");
        PlayerPrefs.DeleteKey("Tutorial_pocionNueva");

        PlayerPrefs.Save();
    }
}
