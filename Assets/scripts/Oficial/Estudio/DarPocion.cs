
using UnityEngine;

public class DarPocion : MonoBehaviour
{
    public Pociones pocionDelCubo;

    public FirstPersonMover player;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            bool conseguida = player.CanCogerPocionYObtenerPocion(pocionDelCubo);

            if (!conseguida)
            {
                Debug.Log("No tienes huecos libres para otra poción.");
            }
        }
    }
}
