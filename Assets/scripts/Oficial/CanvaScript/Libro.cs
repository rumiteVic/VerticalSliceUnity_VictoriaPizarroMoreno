using UnityEngine;
public class Libro : MonoBehaviour
{
    [Header("Paginas del libro")]
    public GameObject[] paginas;

    int paginaActual = 0;

    void Start()
    {
        MostrarPagina();
    }

    public void SiguientePagina()
    {
        if (paginaActual < paginas.Length - 1)
        {
            paginaActual++;
            MostrarPagina();
        }
    }

    public void AnteriorPagina()
    {
        if (paginaActual > 0)
        {
            paginaActual--;
            MostrarPagina();
        }
    }
    void MostrarPagina()
    {
        // Desactivar todas las páginas
        for (int i = 0; i < paginas.Length; i++)
        {
            paginas[i].SetActive(false);
        }

        // Activar solamente la página actual
        paginas[paginaActual].SetActive(true);
    }
}
