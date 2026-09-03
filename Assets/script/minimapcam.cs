using UnityEngine;

public class minimapcam : MonoBehaviour
{
    public Transform taxi;
    public float height = 50f;

    void LateUpdate()
    {
        transform.position = new Vector3(
            taxi.position.x,
            height,
            taxi.position.z
        );
        transform.rotation = Quaternion.Euler(
          90f,                  // Look straight down
          taxi.eulerAngles.y,   // Same Y rotation as taxi
          0f
      );
    }
    
    void Start()
    {
        taxi = gamemaanager.instance.currennttaxi.transform;
        Debug.Log("Taxi = " + taxi.name);
    }
}
