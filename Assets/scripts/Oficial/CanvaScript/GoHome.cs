using UnityEngine;
using UnityEngine.SceneManagement;
public class GoHome : MonoBehaviour
{
    public MainMenu_UI menu;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            menu.GoToMainMenu();
        }
    }

}
