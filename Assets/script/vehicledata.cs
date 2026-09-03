using UnityEngine;
 [CreateAssetMenu(fileName = "New Vehicle", menuName = "Garage/Vehicle Data")]

public class vehicledata : ScriptableObject
{
    public string vehicleName;
    public GameObject vehiclePrefab;
    public float topSpeed;
    public string acceleration;
    public int price;
}
