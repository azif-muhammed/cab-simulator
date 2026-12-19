using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class passenegr : MonoBehaviour
{
    public float speed = 2f;
    public Transform target;
    public bool walk,walkToExit;
    public gamemaanager gm;
    public float groundOffset = 0.5f;
    public Animator animator;
    public minimapdestnation mmd;
    public Transform exitTarget;
    public AudioSource source;
    public AudioClip clip;
    public void WalkToTaxi(Transform taxi)
    {
        Debug.Log("walktotaxi is called");
        walk = true;
     //   gm.istrip = true;
        target = taxi;

        Debug.Log("Target: " + target.name);

    }
    public void WalkToExit(Transform point)
    {
        exitTarget = point;
        walkToExit = true;
    }
    IEnumerator checkTaxiDisance()
    {
        while (!walk)
        {
            float distance = Vector3.Distance(transform.position, gm.taxi.transform.position);
            if (distance <= 5f)
            {
                Debug.Log("Taxi is near staart walking");
                WalkToTaxi(gm.taxi);
                yield break;
            }
            if (distance <= 10f)
            {
                animator.SetTrigger("wave");
                source.PlayOneShot(clip);
                yield return new WaitForSeconds(5f);
            }
            else
            {
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
    IEnumerator DestroyPassenger()
    {
        yield return new WaitForSeconds(5f);
        Destroy(gameObject);
    }
    void Awake()
    {
        gm=FindAnyObjectByType<gamemaanager>();
        animator = GetComponent<Animator>();
        mmd = FindAnyObjectByType<minimapdestnation>();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(checkTaxiDisance());
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(target);
        if (walkToExit)
        {
            animator.SetBool("iswalking", true);

            Vector3 targetPos = exitTarget.position;
            targetPos.y = transform.position.y;

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime);

            Vector3 lookPos = targetPos;
            transform.LookAt(lookPos);

            if (Vector3.Distance(transform.position, exitTarget.position) < 0.5f)
            {
                walkToExit = false;
                animator.SetBool("iswalking", false);

                // Face the taxi
                Vector3 taxiPos = gm.taxi.position;
                taxiPos.y = transform.position.y;
                transform.LookAt(taxiPos);

                StartCoroutine(DestroyPassenger());
            }

            return;
        }

        animator.SetBool("iswalking", walk);
        if (!walk || target == null)
            return;


        transform.position= Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        /* Debug.Log("Passenger Y: " + transform.position.y);
         Debug.Log("Target Y: " + target.transform.position.y);*/
        float distance = Vector3.Distance(transform.position, gm.taxi.position);
        Debug.Log("Passenger is walking | Distance to Taxi: " + distance);

        transform.LookAt(target);
        if (Vector3.Distance(transform.position, target.position) < 1.5f /*&& gm.istrip == true*/)
        {
            walk = false;
            Debug.Log("Passenger reached the taxi.");
            mmd.destination = gm.currentDrop;
            Debug.Log("Minimap changed to: " + gm.currentDrop.name);
            gamemaanager.instance.timerRunning = true;
            gamemaanager.instance.arrrowmark.SetActive(false);
            transform.gameObject.SetActive(false);
        }
    }
}
