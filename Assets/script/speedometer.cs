using TMPro;
using UnityEngine;

public class speedometer : MonoBehaviour
{
    public Rigidbody carRb;
    public float maxSpeed = 200f;
    public float minAngle = -3f;      
    public float maxAngle = -190f;
    public float smoothSpeed = 8f;
    private float currentAngle;
    public float speed;
    public TextMeshProUGUI digitalspeed;
    public AnimationCurve speedcurve;
    float timer = 0;
    bool timing = false;
    bool finished = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentAngle = minAngle;
    }

    // Update is called once per frame
    void Update()
    {
        if(carRb == null)
        {
            carRb = fuelmanager.fm.taxiRb;
        }
        speed = carRb.linearVelocity.magnitude * 3.6f;
        speed = Mathf.Clamp(speed, 0f, maxSpeed);

        /*  float targetAngle = Mathf.Lerp(minAngle, maxAngle, speed / maxSpeed);*/


        float targetAngle = speedcurve.Evaluate(speed);
        /*currentAngle = Mathf.Lerp(currentAngle, targetAngle, smoothSpeed * Time.deltaTime);*/
        transform.localRotation = Quaternion.Euler(0, 0, targetAngle);

/*        transform.localRotation = Quaternion.Euler(0f, 0f, currentAngle);*/
        digitalspeed.text = Mathf.RoundToInt(speed)+" km/h";
        if (!timing && !finished && speed > 1f)
        {
            timing = true;
            timer = 0f;
        }

        if (timing)
        {
            timer += Time.deltaTime;

            if (speed >= 100f)
            {
                timing = false;
                finished = true;

                Debug.Log("0-100 Time: " + timer.ToString("F2") + " seconds");
            }
        }
    }
}
