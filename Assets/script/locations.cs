using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class locations : MonoBehaviour
{
    public string locationName;
    public gamemaanager gm;
    public minimapdestnation mmd;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("taxi"))
            return;

        Debug.Log("Taxi entered location: " + locationName);

        Debug.Log("GM Pickup = " + gm.currentPickup.name);
        Debug.Log("This Transform = " + transform.name);

        if (gm.currentPickup == transform)
        {
           StartCoroutine(pickpasseneger(other.attachedRigidbody, other.transform));
        }
        else
        {
            Debug.Log("Pickup doesn't match!");
        }
        if(gm.currentDrop == transform)
        {
            /* Debug.Log("Passenger dropped off at: " + locationName);
             gm.currentpassengeer.transform.position = gm.taxiExitPoint.transform.position;
             gm.currentpassengeer.SetActive(true);*/


            StartCoroutine(dropPassenger(other.attachedRigidbody));
        }
        else
        {
            Debug.Log("Drop doesn't match!");
        }
    }
    IEnumerator pickpasseneger(Rigidbody taxirb,Transform taxi)
    {
        while (true)
        {
            Debug.Log("Taxi Stopped");

            if (taxirb.linearVelocity.magnitude < 0.1f)
            {
                yield return new WaitForSeconds(1f);
                if(taxirb.linearVelocity.magnitude < 0.1f)
                {
                    Debug.Log("Passenger walking");
                    gm.currentpassengeer.GetComponent<passenegr>().WalkToTaxi(taxi);
                    Debug.Log("Passenger picked up at: " + locationName);
                    Debug.Log("Changing minimap to drop point: " + gm.currentDrop.name);
                    mmd.destination = gm.currentDrop;
                    Debug.Log("New Destination: " + mmd.destination.name);
                    //gm.istrip = false;
                    yield break;
                }
            }
            yield return null;
        }
    }
    IEnumerator dropPassenger(Rigidbody taxirb)
    {
        while (true)
        {
            if(taxirb.linearVelocity.magnitude<0.1f)
            {
               yield return new WaitForSeconds(1f);
                if (taxirb.linearVelocity.magnitude < 0.1f)
                {
                    Debug.Log("Passenger dropped off at: " + locationName);
                    gm.currentpassengeer.transform.position = gm.taxiExitPoint.transform.position;
                    gm.currentpassengeer.SetActive(true);
                    gm.isTrip = false;
                    mmd.destination = null;
                    gm.rideInfoPanel.SetActive(false);
                    Debug.Log("Destination after null: " + mmd.destination);
                    yield  break;
                }
            }
            yield return null;
        }
    }
}
