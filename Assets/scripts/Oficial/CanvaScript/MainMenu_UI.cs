using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu_UI : MonoBehaviour
{

    public GameObject mainMenu;
    public GameObject menuOpciones;
    public GameObject menuPausa;
    public GameObject menuControles;
    public GameObject HUD;
    public GameObject libro;

    //Inventario
    public GameObject menuMortero;
    public GameObject inventarioItemPlayer;
    public GameObject inventarioItemArmario;
    public GameObject inventarioPocionArmario;
    public GameObject inventarioPocionPlayer;
    public GameObject menuPocion;

    public GameObject menuInventarioASecas;

    public GameObject fImage;
    //aaaaaaaaaa

    public bool isMainMenu;
    bool isLibroAbierto =false;

    [Header("Contenedores de items (para Inventario)")]
    public Transform contenidoItemsJugador;   // el Content dentro de inventarioItemPlayer
    public Transform contenidoItemsArmario;   // opcional, puede quedar vacío
    public Transform contenidoItemsASecas;    // el Content dentro de menuInventarioASecas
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
            CerrarTodoInventario();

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
            CerrarTodoInventario();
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

    public void PlayGame()
    {
        SceneManager.LoadScene("Estudio");
    }

    public void GoToMainMenu()
    {
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        HUD.SetActive(true);
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToOptions()
    {
        CerrarTodoInventario();
        mainMenu.SetActive(false);
        menuOpciones.SetActive(true);
        menuPausa.SetActive(false);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
    }
    public void SalirGame()
    {
        Application.Quit();
    }

    public void GoToPauseMenu()
    {
        CerrarTodoInventario();
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(true);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
    }

    public void ReturnButton()
    {

        if (isMainMenu)
        {
            GoToMainMenu();
        }
        else
        {
            GoToPauseMenu();
        }
        CerrarTodoInventario();
    }
    public void GoToControlMenu()
    {
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        menuControles.SetActive(true);
        HUD.SetActive(false);
        libro.SetActive(false);
        CerrarTodoInventario();
    }

    //Botones del hud
    public void PauseJuego()
    {

        Time.timeScale = 0f;
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(true);
        menuControles.SetActive(false);
        HUD.SetActive(false);
        libro.SetActive(false);
        CerrarTodoInventario();
    }

    public void ReturnToGame()
    {
        CerrarTodoInventario();
        Time.timeScale = 1f;
        mainMenu.SetActive(false);
        menuOpciones.SetActive(false);
        menuPausa.SetActive(false);
        menuControles.SetActive(false);
        HUD.SetActive(true);
        libro.SetActive(false);
    }

    public void AbrirYCerrarLibro()
    {
        CerrarTodoInventario();

        if (isLibroAbierto)
        {
            mainMenu.SetActive(false);
            menuOpciones.SetActive(false);
            menuPausa.SetActive(false);
            menuControles.SetActive(false);

            HUD.SetActive(true);
            libro.SetActive(false);

            isLibroAbierto = false;
        }
        else
        {
            mainMenu.SetActive(false);
            menuOpciones.SetActive(false);
            menuPausa.SetActive(false);
            menuControles.SetActive(false);

            HUD.SetActive(false);
            libro.SetActive(true);

            isLibroAbierto = true;
        }
    }

    public void CerrarTodoInventario()
    {
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(false);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
        HUD.SetActive(true);
        menuInventarioASecas.SetActive(false);
        Debug.Log("bye");
    }

    public void AbrirMortero()
    {
        Debug.Log("hiii");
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
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(false);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(true);
        menuPocion.SetActive(true);
    }

    public void AbrirArmarioItems()
    {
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
        CerrarHud();
        menuMortero.SetActive(false);
        inventarioItemPlayer.SetActive(true);
        inventarioItemArmario.SetActive(false);
        inventarioPocionArmario.SetActive(false);
        inventarioPocionPlayer.SetActive(false);
        menuPocion.SetActive(false);
    }

    public void InventarioPociones()
    {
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
        CerrarTodoInventario();
        CerrarHud();
        menuInventarioASecas.SetActive(true);
    }

    public void CerrarHud()
    {
        HUD.SetActive(false);
    }

    public void MostrarEfe()
    {
        fImage.SetActive(true);
    }

    public void OcultarEfe()
    {
        fImage.SetActive(false);
    }
}