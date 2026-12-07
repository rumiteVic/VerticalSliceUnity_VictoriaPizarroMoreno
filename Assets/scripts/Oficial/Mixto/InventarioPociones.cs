using UnityEngine;
using System.Collections.Generic;
using System;

public class InventarioPociones : MonoBehaviour
{
    public static InventarioPociones Instance;

    [System.Serializable]
    public class PocionGuardada
    {
        public Pociones datos;
        public int usosRestantes;
        public int cantidad;

        public PocionGuardada(Pociones datos, int usos)
        {
            this.datos = datos;
            usosRestantes = usos;
            cantidad = 1;
        }
    }

    [Header("INVENTARIO DEL ARMARIO")]
    public List<PocionGuardada> pocionesArmario =
        new List<PocionGuardada>();

    [Header("INVENTARIO DEL JUGADOR - 2 HUECOS")]
    public PocionGuardada[] pocionesJugador =
        new PocionGuardada[2];

    public event Action OnJugadorCambiado;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Un hueco está vacío si es null O si Unity lo ha rellenado con un objeto sin datos.
    private bool HuecoVacio(int i)
    {
        return pocionesJugador[i] == null || pocionesJugador[i].datos == null;
    }

    // ARMARIO
    public void AddPocionArmario(Pociones datos, int usos)
    {
        if (datos == null || usos <= 0)
            return;

        foreach (PocionGuardada slot in pocionesArmario)
        {
            // Agrupa solo si coinciden tipo y usos.
            if (slot.datos == datos && slot.usosRestantes == usos)
            {
                slot.cantidad++;
                return;
            }
        }

        pocionesArmario.Add(new PocionGuardada(datos, usos));
    }

    // JUGADOR
    public bool AddPocionJugador(Pociones datos)
    {
        if (datos == null)
            return false;

        for (int i = 0; i < 2; i++)
        {
            if (HuecoVacio(i))
            {
                pocionesJugador[i] =
                    new PocionGuardada(datos, datos.usosTotales);

                OnJugadorCambiado?.Invoke();
                return true;
            }
        }

        return false;
    }

    // ARMARIO -> JUGADOR
    public bool PasarAlJugador(int indiceArmario)
    {
        if (indiceArmario < 0 ||
            indiceArmario >= pocionesArmario.Count)
            return false;

        int huecoLibre = -1;

        for (int i = 0; i < 2; i++)
        {
            if (HuecoVacio(i))
            {
                huecoLibre = i;
                break;
            }
        }

        if (huecoLibre == -1)
            return false;

        PocionGuardada grupo = pocionesArmario[indiceArmario];

        pocionesJugador[huecoLibre] =
            new PocionGuardada(grupo.datos, grupo.usosRestantes);

        grupo.cantidad--;

        if (grupo.cantidad <= 0)
            pocionesArmario.RemoveAt(indiceArmario);

        OnJugadorCambiado?.Invoke();
        return true;
    }

    // JUGADOR -> ARMARIO
    public bool PasarAlArmario(int indiceJugador)
    {
        if (indiceJugador < 0 || indiceJugador >= 2)
            return false;

        if (HuecoVacio(indiceJugador))
            return false;

        PocionGuardada pocion = pocionesJugador[indiceJugador];

        AddPocionArmario(pocion.datos, pocion.usosRestantes);

        pocionesJugador[indiceJugador] = null;

        OnJugadorCambiado?.Invoke();
        return true;
    }

    // GASTAR USOS
    public void GastarUso(int indice)
    {
        if (indice < 0 || indice >= 2 || HuecoVacio(indice))
            return;

        PocionGuardada pocion = pocionesJugador[indice];

        pocion.usosRestantes--;

        if (pocion.usosRestantes <= 0)
            pocionesJugador[indice] = null;

        OnJugadorCambiado?.Invoke();
    }

    // CONSULTAR INVENTARIO DEL JUGADOR
    public Pociones ObtenerPocion(int indice)
    {
        if (indice < 0 || indice >= 2)
            return null;

        if (HuecoVacio(indice))
            return null;

        return pocionesJugador[indice].datos;
    }

    public int ObtenerUsos(int indice)
    {
        if (indice < 0 || indice >= 2)
            return 0;

        if (HuecoVacio(indice))
            return 0;

        return pocionesJugador[indice].usosRestantes;
    }

    public bool TieneHuecoLibre()
    {
        return HuecoVacio(0) || HuecoVacio(1);
    }
}