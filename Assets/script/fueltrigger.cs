using UnityEngine;

public class fueltrigger : MonoBehaviour
{
    public GameObject fuelbuttton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fuelbuttton.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
       
        if (other.CompareTag("taxi")&&!gamemaanager.instance.isTrip)
        {
            fuelbuttton.SetActive(true);
        }
      
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("taxi"))
        {
            fuelbuttton.SetActive(false);
        }
    }

}
