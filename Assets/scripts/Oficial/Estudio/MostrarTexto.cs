using UnityEngine;
using TMPro;
using System.Collections;
public class MostrarTexto : MonoBehaviour
{
    public TextMeshProUGUI texto;
    public float duration = 2f;

    // Update is called once per frame
    public void MostrarMensaje()
    {
        StartCoroutine(MostrarElTexto());
    }

    public IEnumerator MostrarElTexto()
    {
        texto.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        texto.gameObject.SetActive(false);
    }

    public void MostrarMensaje2(string whatObjeto)
    {
        StartCoroutine(MostrarElTexto2(whatObjeto));
    }

    public IEnumerator MostrarElTexto2(string whatObjeto)
    {
        texto.gameObject.SetActive(true);
        texto.text = "Has recogido: " + whatObjeto;
        yield return new WaitForSeconds(duration);
        texto.gameObject.SetActive(false);
    }
}
