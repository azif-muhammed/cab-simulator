using TMPro;
using Unity.AppUI.UI;
using UnityEngine;
using UnityEngine.AI;
public class gamemaanager : MonoBehaviour
{
    public Transform []location;
    public Transform currentPickup;
    public Transform currentDrop;
    public TextMeshProUGUI pickup, drop, fair, time,distancetext;
    public GameObject passenger,currentpassengeer, taxiExitPoint;
    [Header("Fare Settings")]
    public float baseFare = 50f;
    public float farePerMeter = 2f;
    public float fare;
    public float currentFare;
   public bool isTrip;
    public minimapdestnation mmd;
    public GameObject accept, reject, rideInfoPanel;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rideInfoPanel.SetActive(false);
        InvokeRepeating(nameof(checkForNewRide), 60f, 60f);
    }
    void checkForNewRide()
    {
        if (isTrip)
        {
            Debug.Log("Playerr is on trip");
        }
        else
        {
            GenerateRide();
        }
    }
    public void GenerateRide()
    {
        rideInfoPanel.SetActive(true);
        int pickupIndex = Random.Range(0, location.Length);
        int dropIndex;
        do
        {
            dropIndex = Random.Range(0, location.Length);
        }
        while (dropIndex == pickupIndex);
        currentPickup = location[pickupIndex];
        currentDrop = location[dropIndex];
        Debug.Log("Pickup: " + currentPickup.name + ", Drop: " + currentDrop.name);
        pickup.text= currentPickup.name;
        drop.text= currentDrop.name;
        currentpassengeer= Instantiate(passenger, currentPickup.position, Quaternion.identity);
        float straightdistance=Vector3.Distance(currentPickup.position, currentDrop.position);
        float roaddistance=Getroaaddistance(currentPickup.position, currentDrop.position);
        float straightFare = baseFare + (straightdistance * farePerMeter);
        float roadFare = baseFare + (roaddistance * farePerMeter);
        Debug.Log("Straight Distance: " + straightdistance + " meters, Straight Fare: " + straightFare);
        Debug.Log("Road Distance: " + roaddistance + " meters, Road Fare: " + roadFare);
        fair.text="$" + roadFare.ToString("F2");
        distancetext.text=roaddistance.ToString("F2") + " m";
        float Getroaaddistance(Vector3 start, Vector3 end)
        {
            NavMeshPath path = new NavMeshPath();
            NavMesh.CalculatePath(start, end, NavMesh.AllAreas, path);
            float distance = 0f;
            for (int i = 1; i < path.corners.Length; i++)
            {
                distance += Vector3.Distance(path.corners[i - 1], path.corners[i]);
            }
            return distance;
        }
    }
    public void acceptride()
    {
        mmd.destination = currentPickup;
        isTrip = true;
        accept.SetActive(false);
        reject.SetActive(false);
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
