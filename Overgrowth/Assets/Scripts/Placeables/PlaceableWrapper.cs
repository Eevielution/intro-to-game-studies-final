using UnityEngine;

public class PlaceableWrapper : MonoBehaviour
{
    public Placeable placeable;
    public PlantData plantData;
    public int health;
    public bool hasThorns;

    public void Start()
    {
        health = placeable.health;
    }
}
