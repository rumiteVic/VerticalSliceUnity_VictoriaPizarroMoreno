using UnityEngine;

public class CreditsButton : MonoBehaviour
{

    public GameObject credits;
    public MainMenu_UI menu;
    public void OnSeeCredits()
    {
        menu.buttonClick.Play();
        menu.mainMenu.SetActive(false);
        credits.SetActive(true);
    }
    public void OnExitCredits()
    {
        menu.buttonClick.Play();
        credits.SetActive(false);
        menu.mainMenu.SetActive(true);
    }
}
