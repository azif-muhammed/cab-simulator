using UnityEngine;

public class traffic : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 10f;
    public float turnSpeed = 5f;
    public float detectionDistance = 10f;
    public float detectionRadius = 1f;
    public LayerMask vehicleLayer;
    private int currentWaypoint = 0;
    public bool stopVehicle;

    private bool isHonking = false;


    void Update()
    {
        if (stopVehicle)
        {
            return;
        }
        Transform target = waypoints[currentWaypoint];
       /* Debug.Log(
      "Current: " + currentWaypoint +
      "  Distance: " + Vector3.Distance(transform.position, target.position));*/
        if (waypoints.Length == 0)
            return;

        RaycastHit hit;

        Vector3 rayStart = transform.position + Vector3.up * 0.5f;

        if (Physics.Raycast(rayStart, transform.forward, out hit, detectionDistance))
           /* if (Physics.SphereCast(rayStart, detectionRadius, transform.forward, out hit, detectionDistance, vehicleLayer))*/
        {
               
                Debug.DrawRay(rayStart, transform.forward * detectionDistance, Color.red);

                if (hit.collider.CompareTag("Vehicle") || hit.collider.CompareTag("taxi"))
                {
                if (!isHonking && hit.collider.CompareTag("taxi"))
                {
                    gamemaanager.instance.source.PlayOneShot(gamemaanager.instance.hornsound);
                    isHonking = true;
                }

                return;
            }
        }
            else
            {
            isHonking = false;
            Debug.DrawRay(rayStart, transform.forward * detectionDistance, Color.green);
            }

        Vector3 direction = (target.position - transform.position).normalized;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime);

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.2f)
        {
            currentWaypoint++;
           /* Debug.Log("Now going to waypoint index: " + currentWaypoint);*/
            if (currentWaypoint >= waypoints.Length)
                currentWaypoint = 0;
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        Vector3 rayStart = transform.position + Vector3.up * 0.5f;

        Gizmos.DrawWireSphere(rayStart, detectionRadius);
        Gizmos.DrawWireSphere(rayStart + transform.forward * detectionDistance, detectionRadius);
        Gizmos.DrawLine(rayStart, rayStart + transform.forward * detectionDistance);
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("taxi"))
        {
            stopVehicle = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("taxi"))
        {
            stopVehicle = false;
        }
    }
}
