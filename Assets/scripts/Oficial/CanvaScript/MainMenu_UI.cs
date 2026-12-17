using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class MainMenu_UI : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject menuOpciones;
    public GameObject menuPausa;
    public GameObject menuControles;
    public GameObject HUD;
    public GameObject libro;
    public GameObject credits;

    //Inventario
    public GameObject menuMortero;
    public GameObject inventarioItemPlayer;
    public GameObject inventarioItemArmario;
    public GameObject inventarioPocionArmario;
    public GameObject inventarioPocionPlayer;
    public GameObject menuPocion;

    public GameObject menuInventarioASecas;

    public GameObject fImage;
    public GameObject aiImage;
    //aaaaaaaaaa

    public bool isMainMenu;
    public bool isLibroAbierto =false;
    public bool isHudAbierto = false;
    bool libroDesdeOtroMenu = false;

    bool morteroAbierto;
    bool inventarioJugadorAbierto;
    bool inventarioArmarioAbierto;
    bool inventarioPocionArmarioAbierto;
    bool inventarioPocionJugadorAbierto;
    bool menuPocionAbierto;
    bool inventarioASecasAbierto;

    public Transform contenidoItemsJugador; 
    public Transform contenidoItemsArmario;
    public Transform contenidoItemsASecas;
    public AudioSource buttonClick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //If es MainMenu, mostrar mainMenu
        if (isMainMenu)
        {
            mainMenu.SetActive(true);
            menuOpciones.SetActive(false);
            menuPausa.SetActive(false);
            menuControles.SetActive(false);
            HUD.SetActive(false);
            libro.SetActive(false);
            isHudAbierto = false;
            Cursor.visible = true;

        }
        //Sino mostrar hud del game
        else
        {
            mainMenu.SetActive(false);
            menuOpciones.SetActive(false);
            menuPausa.SetActive(false);
            menuControles.SetActive(false);
            HUD.SetActive(true);
            libro.SetActive(false);
            isHudAbierto = true;
        }
        fImage.SetActive(false);
        if (Inventario.InstanceInventario != null)
        {
            Inventario.InstanceInventario.RegistrarUI(
                contenidoItemsJugador,
                contenidoItemsArmario,
                contenidoItemsASecas);
        }
    }
    public void NewGame()
    {
        buttonClick.Play();

        // Borrar todas las preferencias guardadas
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();

        // Vaciar inventario de objetos
        if (Inventario.InstanceInventario != null)
            Inventario.InstanceInventario.ReiniciarInventario();

        // Vaciar inventario de pociones
        if (InventarioPociones.Instance != null)
            InventarioPociones.Instance.ReiniciarInventario();

        // Borrar cambios de la maqueta
        if (ConexionConMaqueta.Instance != null)
            ConexionConMaqueta.Instance.ReiniciarCambios();
        ReiniciarTutorial();
        // Empezar partida nueva
        SceneManager.LoadScene("Estudio");
    }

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

        Debug.Log("Tutorial reiniciado");
    }
    public void PlayGame()
    {
        buttonClick.Play();
        SceneManager.LoadScene("Estudio");
    }

    public void GoToMainMenu()
    {
        buttonClick.Play();
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        Cursor.visible = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToOptions()
    {
        buttonClick.Play();
        mainMenu.SetActive(false);
        menuOpciones.SetActive(true);
        menuPausa.SetActive(false);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
        isHudAbierto = false;
    }
    public void SalirGame()
    {
        buttonClick.Play();
        Application.Quit();
    }

    public void GoToPauseMenu()
    {
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(true);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
        PauseJuego();
        Cursor.visible = true;
        isHudAbierto = false;
    }

    public void ReturnButton()
    {
        buttonClick.Play();
        if (isMainMenu)
        {
            mainMenu.SetActive(true);
            menuOpciones.SetActive(false);
            menuPausa.SetActive(false);
            menuControles.SetActive(false);
            HUD.SetActive(false);
            libro.SetActive(false);
        }
        else
        {
            GoToPauseMenu();
        }
    }
    public void GoToControlMenu()
    {
        buttonClick.Play();
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        menuControles.SetActive(true);
        HUD.SetActive(false);
        libro.SetActive(false);
        isHudAbierto = false;
    }

    //Botones del hud
    public void PauseJuego()
    {
        buttonClick.Play();
        Time.timeScale = 0f;
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(true);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
        isHudAbierto = false;
    }

    public void ReturnToGame()
    {
        buttonClick.Play();
        Time.timeScale = 1f;
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        menuControles.SetActive(false);
        HUD.SetActive(true);
        isHudAbierto = true;
        libro.SetActive(false);
        if(SceneManager.GetActiveScene().name == "Reino1")
        {
            Cursor.visible = false;
        }
    }

    public void AbrirYCerrarLibro()
    {
        buttonClick.Play();

        if (!isLibroAbierto)
        {
            // Guardamos qué menús estaban abiertos
            morteroAbierto = menuMortero.activeSelf;
            inventarioJugadorAbierto = inventarioItemPlayer.activeSelf;
            inventarioArmarioAbierto = inventarioItemArmario.activeSelf;
            inventarioPocionArmarioAbierto = inventarioPocionArmario.activeSelf;
            inventarioPocionJugadorAbierto = inventarioPocionPlayer.activeSelf;
            menuPocionAbierto = menuPocion.activeSelf;
            inventarioASecasAbierto = menuInventarioASecas.activeSelf;

            // Comprobamos si venimos de otro menú
            libroDesdeOtroMenu =
                morteroAbierto ||
                inventarioJugadorAbierto ||
                inventarioArmarioAbierto ||
                inventarioPocionArmarioAbierto ||
                inventarioPocionJugadorAbierto ||
                menuPocionAbierto ||
                inventarioASecasAbierto;
            if (SceneManager.GetActiveScene().name == "Reino1")
            {
                Cursor.visible = false;
            }
            // Ocultamos los menús
            CerrarTodoInventario();

            HUD.SetActive(false);
            libro.SetActive(true);

            isHudAbierto = false;
            isLibroAbierto = true;
        }
        else
        {
            libro.SetActive(false);
            isLibroAbierto = false;

            if (libroDesdeOtroMenu)
            {
                // Recuperamos exactamente el menú anterior
                menuMortero.SetActive(morteroAbierto);
                inventarioItemPlayer.SetActive(inventarioJugadorAbierto);
                inventarioItemArmario.SetActive(inventarioArmarioAbierto);
                inventarioPocionArmario.SetActive(inventarioPocionArmarioAbierto);
                inventarioPocionPlayer.SetActive(inventarioPocionJugadorAbierto);
                menuPocion.SetActive(menuPocionAbierto);
                menuInventarioASecas.SetActive(inventarioASecasAbierto);

                HUD.SetActive(false);
                isHudAbierto = false;
            }
            else
            {
                // Si veníamos del HUD normal
                HUD.SetActive(true);
                isHudAbierto = true;
            }

            libroDesdeOtroMenu = false;
        }
    }

    public void CerrarTodoInventario()
    {
        buttonClick.Play();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(false);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
        HUD.SetActive(true);
        isHudAbierto = true;
        menuInventarioASecas.SetActive(false);
        if (SceneManager.GetActiveScene().name == "Reino1")
        {
            Cursor.visible = false;
        }
    }

    public void AbrirMortero()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(true);
        inventarioItemPlayer.SetActive(true);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
    }

    public void AbrirCosaPocion()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(true);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(true);
    }

    public void AbrirArmarioItems()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(true);
        inventarioItemArmario.SetActive(true);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
    }

    public void AbrirArmarioPociones()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(false);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(true);
        inventarioPocionPlayer.SetActive(true);
        menuPocion.SetActive(false);
    }

    public void InventarioItems()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(true);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
    }

    public void InventarioDePociones()
    {
        buttonClick.Play();
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(false);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(true);
        menuPocion.SetActive(false);
    }

    public void SoloInventario()
    {
        buttonClick.Play();
        CerrarTodoInventario();
        CerrarHud();
        if (SceneManager.GetActiveScene().name == "Reino1")
        {
            Cursor.visible = true;
        }
        menuInventarioASecas.SetActive(true);
    }

    public void CerrarHud()
    {
        HUD.SetActive(false);
        isHudAbierto = false;
    }

    public void MostrarEfe()
    {
        fImage.SetActive(true);
    }

    public void OcultarEfe()
    {
        fImage.SetActive(false);
    }
    public void MostrarI()
    {
        aiImage.SetActive(true);
    }
    public void OcultarI()
    {
        aiImage.SetActive(false);
    }

    public void OnSeeCredits()
    {
        buttonClick.Play();
        mainMenu.SetActive(false);
        credits.SetActive(true);
    }
    public void OnExitCredits()
    {
        buttonClick.Play();
        credits.SetActive(false);
        mainMenu.SetActive(true);
    }
}
