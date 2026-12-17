using UnityEngine;

public class Raycast : MonoBehaviour
{
    public float distanciaMax = 10f;
    public bool canRaycast;
    public GameObject bola;
    public LayerMask layer;
    public LayerMask canLanzar;
    public GameObject objetoDetectado = null;
    public bool puedeLanzar = false;
    //Para el mortero
    public bool canRaycastMortero;
    public Camera cam;
    public GameObject objetoDetectadoMortero;
    public LayerMask mortero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        canRaycast = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (canRaycast)
        {
            bola.SetActive(true);
            RaycastHit hit;
            if (Physics.Raycast(transform.position, transform.forward, out hit, distanciaMax, layer))
            {
                objetoDetectado = hit.collider.gameObject;
                bola.transform.position = hit.point;
                puedeLanzar = hit.collider.gameObject.layer == LayerMask.NameToLayer("AfectarObjeto");
            }
            else
            {
                puedeLanzar = false;
                objetoDetectado = null;
            }
        }
        else
        {
            bola.SetActive(false);
        }
        if (canRaycastMortero)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hitMortero, distanciaMax, mortero))
            {
                objetoDetectadoMortero = hitMortero.collider.gameObject;
            }
            else
            {
                objetoDetectadoMortero = null;
            }
        }
        else
        {
            objetoDetectadoMortero = null;
        }
    }
}
