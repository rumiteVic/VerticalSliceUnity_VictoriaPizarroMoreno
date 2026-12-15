using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class NewRotationCamera : MonoBehaviour
{
    float limitMax = 60f;
    float limitMin = -70f;
    public Camera cam;
    private InputSystem_Actions input;
    public GameObject pivot;
    Vector2 mos_pos;

    public float sensibility = 50f;
    float rotacionActual;
    float rotacionZero = 0f;

    public enum WhereMiro
    {
        Ojos,
        Maqueta,
        Mortero,
        Caldero,
        Transicion
    }
    public MainMenu_UI menu;

    float duraTransicion = 1f;
    public WhereMiro vista;

    public Transform whereCamPlayer;
    public Transform whereCamMaqueta;
    public Transform whereCamMortero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        input = new InputSystem_Actions();
        input.Player.Enable();
        cam = Camera.main;
        rotacionActual = cam.transform.rotation.x;
        vista = WhereMiro.Ojos;
    }

    // Update is called once per frame
    void Update()
    {
        if (!menu.isHudAbierto)
        {
            return;
        }
        if (vista == WhereMiro.Ojos || vista == WhereMiro.Maqueta)
        {
            //Cogemos el valor de la posición del ratón
            mos_pos = Mouse.current.delta.ReadValue();

            //Rotamos al jugador entero para que rote sobre si mismo
            transform.RotateAround(pivot.transform.position, Vector3.up, mos_pos.x * sensibility);

            //Cogemos la rotación en eje x de la cámara y le restamos el mos_pos de mirar arriba y abajo para que mire hacia arriba si subimos el mos_pos arriba
            rotacionActual -= mos_pos.y * sensibility;

            if(vista == WhereMiro.Ojos)
            {
                rotacionActual = Mathf.Clamp(rotacionActual, limitMin, limitMax);
            }
            
            //Cambiamos la rotación local de la cámara con los quaternion
            cam.transform.localRotation = Quaternion.Euler(rotacionActual, rotacionZero, rotacionZero);
        }
        
        
    }

    public void IrA(WhereMiro destino)
    {
        if (vista == WhereMiro.Transicion) return;
        if (WhereMiro.Maqueta == destino ||WhereMiro.Mortero == destino)
        {
            menu.OcultarEfe();
            if(WhereMiro.Maqueta == destino)
            {
                Tutorial.Instance.MostrarUnaVez("maqueta", "This model depicts the world around you. Use your potions to alterate it and find new paths.");
            }
            if(WhereMiro.Mortero == destino)
            {
                Tutorial.Instance.MostrarUnaVez("mortero","Left click on the pestle and crush things with it to make more stuff!");
            }
        }
        StartCoroutine(Mover(destino));
    }

    IEnumerator Mover(WhereMiro destino)
    {
        vista = WhereMiro.Transicion;

        Transform meta = destino == WhereMiro.Maqueta ? whereCamMaqueta
                       : destino == WhereMiro.Mortero ? whereCamMortero
                       : whereCamPlayer;

        Vector3 pos0 = cam.transform.position;
        Quaternion rot0 = cam.transform.rotation;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duraTransicion;
            // Se lee meta cada frame para que, al volver, siga al jugador
            cam.transform.SetPositionAndRotation(
                Vector3.Lerp(pos0, meta.position, t),
                Quaternion.Slerp(rot0, meta.rotation, t));
            yield return null;
        }

        cam.transform.SetPositionAndRotation(meta.position, meta.rotation);

        if (destino == WhereMiro.Ojos) rotacionActual = 0f;

        vista = destino;
    }
}
