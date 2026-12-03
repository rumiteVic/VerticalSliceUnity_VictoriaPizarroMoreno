using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NuevoItem", menuName = "Item")]
public class ItemGeneral : ScriptableObject
{

    //Info objeto
    public string itemName;
    public string description;
    public Sprite icon;
    public GameObject prefab;

    public ItemGeneral morteroResult;

    void Start()
    {
        if(morteroResult == null)
        {
            morteroResult = null;
        }
    }
}
