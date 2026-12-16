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

    private Queue<string> colaMensajes = new Queue<string>();
    private bool mostrandoMensaje = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Comprobar si ya se ha mostrado
    public bool YaSeMostro(string id)
    {
        return PlayerPrefs.GetInt("Tutorial_" + id, 0) == 1;
    }

    // Guardar que ya se ha mostrado
    public void MarcarComoMostrado(string id)
    {
        PlayerPrefs.SetInt("Tutorial_" + id, 1);
        PlayerPrefs.Save();
    }

    // Mostrar un mensaje solamente una vez
    public void MostrarUnaVez(string id, string mensaje)
    {
        if (YaSeMostro(id))
            return;

        MarcarComoMostrado(id);
        AñadirMensaje(mensaje);
    }

    public void AñadirMensaje(string mensaje)
    {
        colaMensajes.Enqueue(mensaje);

        if (!mostrandoMensaje)
            StartCoroutine(MostrarCola());
    }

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
    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
