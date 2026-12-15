using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
public class MusicScript : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider sliderMusica;
    public Slider sliderEfectos;

    const string CLAVE_MUSICA = "MUSIC";
    const string CLAVE_SFX = "SFX";

    float musica = 0f;
    float efectos = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        musica = PlayerPrefs.GetFloat(CLAVE_MUSICA, 1f);
        efectos = PlayerPrefs.GetFloat(CLAVE_SFX, 1f);

        sliderMusica.value = musica;
        sliderEfectos.value = efectos;
        sliderMusica.onValueChanged.AddListener(CambiarMusica);
        sliderEfectos.onValueChanged.AddListener(CambiarEfectos);
    }

    public void CambiarMusica(float valor)
    {
        mixer.SetFloat("MUSIC", ConvertirDecibelios(valor));

        PlayerPrefs.SetFloat(CLAVE_MUSICA, valor);
        PlayerPrefs.Save();
    }

    public void CambiarEfectos(float valor)
    {
        mixer.SetFloat("SFX", ConvertirDecibelios(valor));

        PlayerPrefs.SetFloat(CLAVE_SFX, valor);
        PlayerPrefs.Save();
    }

    private float ConvertirDecibelios(float valor)
    {
        if (valor <= 0.0001f)
            return -80f;

        return Mathf.Log10(valor) * 20f;
    }
}
