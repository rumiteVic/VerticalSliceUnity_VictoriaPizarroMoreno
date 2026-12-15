
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SensibilidadFirst : MonoBehaviour
{
    public Slider sliderSensibilidad;
    public TMP_Text textoValor;
    public NewRotationCamera camara;

    const string CLAVE = "SensibilidadFP";

    void Start()
    {
        float sensibilidad = PlayerPrefs.GetFloat(CLAVE, 0.15f);

        sliderSensibilidad.minValue = 0.01f;
        sliderSensibilidad.maxValue = 1f;

        sliderSensibilidad.SetValueWithoutNotify(sensibilidad);

        camara.sensibility = sensibilidad;

        ActualizarTexto(sensibilidad);

        sliderSensibilidad.onValueChanged.AddListener(CambiarSensibilidad);
    }

    public void CambiarSensibilidad(float valor)
    {
        camara.sensibility = valor;

        PlayerPrefs.SetFloat(CLAVE, valor);
        PlayerPrefs.Save();

        ActualizarTexto(valor);
    }

    void ActualizarTexto(float valor)
    {
        if (textoValor != null)
            textoValor.text = valor.ToString("F1");
    }
}
