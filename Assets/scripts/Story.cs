
using System.Collections;
using UnityEngine;
using TMPro;

public class Story : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject botonF;

    [Header("Dialogue")]
    [SerializeField, TextArea(4, 6)]
    private string[] dialogue;

    [Header("Activation")]
    [SerializeField] private bool iniciarAlComenzar = false;
    [SerializeField] private bool activarUnaVez = true;
    [SerializeField] private string idDialogo;

    [Header("Settings")]
    [SerializeField] private float typingTime = 0.05f;

    private int lineIndex = 0;
    private bool playerNearby = false;
    private bool dialogueStart = false;
    private bool typing = false;

    private Coroutine corrutinaTexto;

    public InputSystem_Actions input;
    public FirstPersonMover move;
    public CharacterMover mover;

    private string ClaveDialogo
    {
        get
        {
            if (iniciarAlComenzar)
                return "bienvenida";

            return "npc_" + idDialogo;
        }
    }


    void Start()
    {
        dialoguePanel.SetActive(false);
        botonF.SetActive(false);

        input = new InputSystem_Actions();
        input.Player.Enable();

        if (iniciarAlComenzar)
        {
            // El tutorial inicial empieza autom�ticamente,
            // pero solo la primera vez.
            StartDialogue();
            if(move != null){
                move.enabled = false;
            }
            if(mover != null){
                move.enabled = false;
            }
        }
    }

    void Update()
    {
        if (!dialogueStart)
        {
            if (!iniciarAlComenzar &&
                playerNearby &&
                input.Player.Interact.WasPressedThisFrame())
            {
                StartDialogue();
            }

            return;
        }

        // Avanzar di�logo
        if (input.Player.Attack.WasPressedThisFrame())
        {
            if (typing)
            {
                if (corrutinaTexto != null)
                    StopCoroutine(corrutinaTexto);

                dialogueText.text = dialogue[lineIndex];
                typing = false;
                corrutinaTexto = null;
            }
            else
            {
                NextDialogueLine();
            }
        }
    }

    private bool YaSeMostro()
    {
        if (Tutorial.Instance != null)
            return Tutorial.Instance.YaSeMostro(ClaveDialogo);

        return PlayerPrefs.GetInt("Tutorial_" + ClaveDialogo, 0) == 1;
    }

    private void GuardarDialogo()
    {
        if (Tutorial.Instance != null)
            Tutorial.Instance.MarcarComoMostrado(ClaveDialogo);
        else
        {
            PlayerPrefs.SetInt("Tutorial_" + ClaveDialogo, 1);
            PlayerPrefs.Save();
        }
    }
    private void StartDialogue()
    {
        if (dialogueStart || dialogue == null || dialogue.Length == 0)
            return;

        if (activarUnaVez && YaSeMostro())
            return;

        if (activarUnaVez)
            GuardarDialogo();

        dialogueStart = true;
        botonF.SetActive(false);
        dialoguePanel.SetActive(true);

        lineIndex = 0;
        corrutinaTexto = StartCoroutine(ShowLine());
    }


    private void NextDialogueLine()
    {
        lineIndex++;

        if (lineIndex < dialogue.Length)
        {
            corrutinaTexto = StartCoroutine(ShowLine());
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        dialogueStart = false;
        dialoguePanel.SetActive(false);
        typing = false;
        corrutinaTexto = null;

        if (playerNearby && !iniciarAlComenzar)
        {
            if (!activarUnaVez || !YaSeMostro())
            {
                botonF.SetActive(true);
            }
            if(move != null)
            {
                move.enabled = true;
            }
            if(mover != null){
                move.enabled = true;
            }
        }
    }

    private IEnumerator ShowLine()
    {
        typing = true;
        dialogueText.text = "";

        foreach (char ch in dialogue[lineIndex])
        {
            dialogueText.text += ch;
            yield return new WaitForSeconds(typingTime);
        }

        typing = false;
        corrutinaTexto = null;
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerNearby = true;

        if (!iniciarAlComenzar && !dialogueStart)
        {
            if (!activarUnaVez || !YaSeMostro())
                botonF.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (!collision.CompareTag("Player"))
            return;

        playerNearby = false;
        botonF.SetActive(false);
    }

    private void OnDestroy()
    {
        if (input != null)
        {
            input.Player.Disable();
            input.Dispose();
        }
    }
}
