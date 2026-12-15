
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class MiniJuego : MonoBehaviour
{
    [Header("Interfaz")]
    public RectTransform barra;
    public RectTransform zonaCorrecta;
    public RectTransform indicador;

    public TMP_Text textoIntentos;
    public TMP_Text textoResultado;

    [Header("Configuración")]
    public float velocidadIndicador = 400f;
    public int maxIntentos = 2;

    private int intentosRestantes;
    private bool jugando;

    private Action<bool> alTerminar;
    public GameObject miniJueguito;
    public void Iniciar(Action<bool> resultado)
    {
        miniJueguito.SetActive(true);
        alTerminar = resultado;
        intentosRestantes = maxIntentos;
        jugando = true;

        textoResultado.text = "";
        ActualizarIntentos();
        indicador.anchoredPosition = new Vector2(
            -barra.rect.width / 2f,
            indicador.anchoredPosition.y
        );
    }

    private void Update()
    {
        if (!jugando)
            return;

        float ancho = barra.rect.width;

        float posicion = Mathf.PingPong(
            Time.time * velocidadIndicador,
            ancho
        );

        indicador.anchoredPosition = new Vector2(
            posicion - ancho / 2f,
            indicador.anchoredPosition.y
        );

        if (Input.GetMouseButtonDown(0))
            ComprobarTiming();
    }

    private void ComprobarTiming()
    {
        float posicion = indicador.anchoredPosition.x;
        float centro = zonaCorrecta.anchoredPosition.x;
        float mitad = zonaCorrecta.rect.width / 2f;

        if (posicion >= centro - mitad &&
            posicion <= centro + mitad)
        {
            Terminar(true);
            return;
        }

        intentosRestantes--;
        ActualizarIntentos();

        if (intentosRestantes <= 0)
        {
            textoResultado.text = "¡Has fallado!";
            Terminar(false);
        }
        else
        {
            textoResultado.text = "¡Fallaste! Te queda un intento.";
        }
    }

    private void ActualizarIntentos()
    {
        textoIntentos.text =
            "Intentos restantes: " + intentosRestantes;
    }

    private void Terminar(bool exito)
    {
        jugando = false;

        Action<bool> callback = alTerminar;
        alTerminar = null;

        callback?.Invoke(exito);
        miniJueguito.SetActive(false);
    }
}

