
using UnityEngine;

public class carsound : MonoBehaviour
{

    public AudioSource audioSource;

    public AudioClip engineClip;
    public AudioClip engineFailureClip;

    public PrometeoCarController carController;
    public fuelmanager fuelManager;

    public float minPitch = 0.8f;
    public float maxPitch = 2f;
    public PrometeoTouchInput throttleButton, reverseButton;
    public static carsound cs;
    private void Awake()
    {
        cs = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource.clip = engineClip;
        audioSource.loop = true;
        audioSource.Play();
    }
    public void hornsound()
    {
        audioSource.PlayOneShot(gamemaanager.instance.horn);
    }
    // Update is called once per frame
    void Update()
    {
        if(carController == null)
        {
            carController=gamemaanager.instance.currennttaxi.GetComponent<PrometeoCarController>();
        }
        if(fuelManager == null)
        {
            fuelManager = fuelmanager.fm;
        }
        bool tryingToMove =
      Input.GetKey(KeyCode.W) ||
      Input.GetKey(KeyCode.S)/*||
      throttleButton.buttonPressed||
        reverseButton.buttonPressed*/ ;
    
        Debug.Log("Trying To Move = " + tryingToMove);

      //  Debug.Log("Fuel = " + fuelManager.currentFuel);

        // Out of fuel
        /*        if (fuelManager.currentFuel <= 0)
                {
                    Debug.Log("OUT OF FUEL");

                    if (tryingToMove)
                    {
                        Debug.Log("Trying to play failure sound");

                        Debug.Log("Failure Clip = " + engineFailureClip);
                        if (audioSource.clip != engineFailureClip)
                        {
                            audioSource.Stop();
                            audioSource.clip = engineFailureClip;
                            audioSource.loop = true;
                            audioSource.Play();
                            Debug.Log("Current Clip = " + audioSource.clip.name);
                            Debug.Log("Is Playing = " + audioSource.isPlaying);
                        }
                    }
                    else
                    {
                        audioSource.Stop();

                    }
                    return;

                }*/
        if (fuelManager.currentFuel <= 0)
        {
            Debug.Log("OUT OF FUEL");

            if (tryingToMove)
            {
                if (audioSource.clip != engineFailureClip)
                {
                    audioSource.Stop();
                    audioSource.clip = engineFailureClip;
                    audioSource.loop = true;
                    audioSource.Play();
                }
                else if (!audioSource.isPlaying)
                {
                    // Clip finished, start it again
                    audioSource.loop = true;
                    audioSource.Play();
                }
            }
            else
            {
                // Player stopped pressing accelerator/reverse
                if (audioSource.clip == engineFailureClip)
                {
                    audioSource.Stop();
                }
            }

            return;
        }

        // Fuel available
        if (audioSource.clip != engineClip)
        {
            audioSource.Stop();
            audioSource.clip = engineClip;
            audioSource.loop = true;
            audioSource.Play();
        }

        float speedPercent = Mathf.Abs(carController.carSpeed) / carController.maxSpeed;
        audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, speedPercent);
    }
}

