using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NuevaReceta", menuName = "Alquimia/Receta")]
public class RecetaPocion : ScriptableObject
{
    public string nombreReceta;

    public List<ItemGeneral> ingredientes;

    public Pociones resultado;
}
