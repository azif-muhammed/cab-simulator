using System.Collections;
using Unity.Multiplayer.PlayMode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class locations : MonoBehaviour
{
    public string locationName;
    public gamemaanager gm;
    public minimapdestnation mmd;
    public Transform droppoint;
    public passenegr  pass;
    public bool isDroppingPassenger = false;
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("taxi"))
            return;
        if (isDroppingPassenger)
            return;
        /* Debug.Log("Taxi entered location: " + locationName);

         Debug.Log("GM Pickup = " + gm.currentPickup.name);
         Debug.Log("This Transform = " + transform.name);*/

        /*if (gm.currentPickup == transform)
        {
           StartCoroutine(pickpasseneger(other.attachedRigidbody, other.attachedRigidbody.transform));
        }
        else
        {
          *//*  Debug.Log("Pickup doesn't match!");*//*
        }*/
        if (gm.currentpassengeer == null)
        {
            Debug.LogWarning("No current passenger. Drop cancelled.");
            return;
        }
        if (gm.currentDrop == transform)
        {
            /* Debug.Log("Passenger dropped off at: " + locationName);
             gm.currentpassengeer.transform.position = gm.taxiExitPoint.transform.position;
             gm.currentpassengeer.SetActive(true);*/

            isDroppingPassenger=true;

                StartCoroutine(dropPassenger(other.attachedRigidbody));
            
        }
        else
        {
            Debug.Log("Drop doesn't match!");
        }
    }
   /* IEnumerator pickpasseneger(Rigidbody taxirb,Transform taxi)
    {
        while (true)
        {
            Debug.Log("Taxi Stopped");

            if (taxirb.linearVelocity.magnitude < 0.1f)
            {
                yield return new WaitForSeconds(1f);
                if(taxirb.linearVelocity.magnitude < 0.1f)
                {

                    if (gm.currentpassengeer == null)
                    {
                        Debug.LogError("Current Passenger is NULL!");
                        yield break;
                    }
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
    }*/
    IEnumerator dropPassenger(Rigidbody taxirb)
    {
        
            while (true)
            {
                if (taxirb.linearVelocity.magnitude < 0.1f)
                {
                    yield return new WaitForSeconds(1f);
                    if (taxirb.linearVelocity.magnitude < 0.1f)
                    {
                        if (gm.currentpassengeer == null)
                        {
                            Debug.LogError("Current Passenger is NULL!");
                            yield break;
                        }
                        Debug.Log("Passenger dropped off at: " + locationName);
                        gm.currentpassengeer.transform.position = gm.taxiExitPoint.transform.position;
                        gm.source.PlayOneShot(gm.faresound);
                        gm.currentpassengeer.SetActive(true);
                        pass = gm.currentpassengeer.GetComponent<passenegr>();
                        pass.WalkToExit(droppoint);
                        gm.isTrip = false;
                    gm.timerRunning = false;
                    gm.destinationMarker.SetActive(false);
                    gm.showrideinfobtn.SetActive(false);
                        mmd.destination = null;
                        gm.rideInfoPanel.SetActive(false);
                        Debug.Log("Fare = " + gm.fare);
                        Debug.Log("Money Before = " + gm.money);
                    float finalFare = gm.timeexpired ? gm.fare * 0.5f : gm.fare;

                    gm.money += finalFare;

                    Debug.Log("Final Fare = " + finalFare);

                    PlayerPrefs.SetFloat("Money", gm.money);
                        PlayerPrefs.Save();
                        isDroppingPassenger = false;
                        Debug.Log("Money After = " + gm.money);

                        Debug.Log("Destination after null: " + mmd.destination);
                        yield break;
                    }
                }
                yield return null;
            }
        
    }
}
