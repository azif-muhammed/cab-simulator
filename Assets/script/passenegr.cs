using UnityEngine;

public class passenegr : MonoBehaviour
{
    public float speed = 2f;
    public Transform target;
    public bool walk;
    public gamemaanager gm;
    public void WalkToTaxi(Transform taxi)
    {
        walk = true;
     //   gm.istrip = true;
        target = taxi;

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!walk || target == null)
            return;
        transform.position= Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        transform.LookAt(target);
        if (Vector3.Distance(transform.position, target.position) < 1.5f /*&& gm.istrip == true*/)
        {
            walk = false;
            Debug.Log("Passenger reached the taxi.");
            transform.gameObject.SetActive(false);
        }
    }
}
