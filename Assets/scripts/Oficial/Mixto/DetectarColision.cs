using UnityEngine;

public class DetectarColision : MonoBehaviour
{
    public SphereCollider sphereColl;

    public int howManyHitsIHaveDone = 0;
    int howManyHitsIHaveToDo = 1;
    public Mortero mortero;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sphereColl = GetComponent<SphereCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("ColisionMortero"))
        {
            howManyHitsIHaveDone++;
            if(howManyHitsIHaveDone >= howManyHitsIHaveToDo)
            {
                mortero.TransformIngrediente();
                howManyHitsIHaveDone = 0;
            }
        }
    }
}
