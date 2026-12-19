using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class gamemaanager : MonoBehaviour
{
    public CinemachineCamera cmCamera;
    public Camera minimapCam;
    public Transform []location;
    public GameObject[] taxiprefabs;
    public Transform currentPickup;
    public Transform taxiSpawnPoint;
    public Transform currentDrop;
    public TextMeshProUGUI pickup, drop, fair, time,distancetext,moneytext,timeText,fuelpowerupstext;
    public GameObject[] passenger;
    public GameObject currentpassengeer, taxiExitPoint;
    [Header("Fare Settings")]
    public float baseFare = 20f;
    public float farePerMeter = 2f;
     public float fare;
    public float currentFare;
   public bool isTrip;
    public minimapdestnation mmd;
    public GameObject accept, reject, rideInfoPanel, hideriddeinfo, showrideinfobtn, settingspnel, pausebtn, pausepanel, powerupspanel, fuelbuybtn,powerupsbtn,usepowerupsbtn;
    public Transform taxi;
    public passenegr pass;
    public GameObject destinationMarker;

    public float maxFuel = 100f;
    public float currentFuel;
    public float fuelConsumptionRate = 0.05f;
    public GameObject currennttaxi;
    public static gamemaanager instance;
    public float money;
    public int fuelpowerups;
    public PrometeoCarController ccarr;
    public float timePerMeter = 0.5f;
    public float remainingTime;
    public bool timerRunning = false;
    public bool timeexpired;
    public AudioSource source;
    public AudioClip acceptridesound, rejectridesound, faresound,generateridesound,moneyspendsound,ridepanelsound,hornsound,horn;
    private bool taxiButtonsWired = false;
    public GameObject arrrowmark;

    void Awake()
    {
            instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int index = PlayerPrefs.GetInt("SelectedTaxi", 0);
        GameObject spwntaxii = Instantiate(taxiprefabs[index], taxiSpawnPoint.position, taxiSpawnPoint.rotation);
        currennttaxi= spwntaxii;
        cmCamera.Target.TrackingTarget = currennttaxi.transform;
        money = PlayerPrefs.GetFloat("Money", 0f);
        rideInfoPanel.SetActive(false);
        InvokeRepeating(nameof(checkForNewRide), 5f, 20f);
        destinationMarker.SetActive(false);
       // currentFuel = PlayerPrefs.GetFloat("CurrentFuel", maxFuel);
        taxi =currennttaxi.transform;
         Transform taxieexit = currennttaxi.transform.Find("exit point");
        taxiExitPoint = taxieexit.gameObject;
        showrideinfobtn.SetActive(false);
        fuelpowerups = PlayerPrefs.GetInt("fuelpowerups", 0);
       /* for (int h = 0; h < location.Length; h++)
        {
            GameObject testpass = Instantiate(passenger[0], location[h].position, location[h].rotation);
        }*/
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
    public void hornsoundbtn()
    {
        source.PlayOneShot(horn);
    }
    public void GenerateRide()
    {
        showrideinfobtn.SetActive(true);
        source.PlayOneShot(generateridesound);
        accept.SetActive(true);
        reject.SetActive(true); 
        Debug.Log("GenerateRide called at: " + Time.time);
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
/*        int randomindex=Random.Range(0, passenger.Length);
        currentpassengeer= Instantiate(passenger[randomindex], currentPickup.position, Quaternion.identity);*/
       /* currentpassengeer.transform.rotation = Quaternion.identity;
        Vector3 dir = taxi.position - currentpassengeer.transform.position;
        dir.y = 0f;
        currentpassengeer.transform.LookAt(taxi);
        Vector3 pos = currentpassengeer.transform.position;
        pos.y = 0f;        // Ground height
        currentpassengeer.transform.position = pos;*/
        float straightdistance=Vector3.Distance(currentPickup.position, currentDrop.position);
        float roaddistance=Getroaaddistance(currentPickup.position, currentDrop.position);
        float straightFare = baseFare + (straightdistance * farePerMeter);
        fare = baseFare + (roaddistance/10 * farePerMeter);
        Debug.Log("Straight Distance: " + straightdistance + " meters, Straight Fare: " + straightFare);
        Debug.Log("Road Distance: " + roaddistance + " meters, Road Fare: " + fare);
        fair.text="$" + fare.ToString("F1");
        distancetext.text=roaddistance.ToString("F2") + " m";
        float rideTime = roaddistance * timePerMeter;

        int minutes = Mathf.FloorToInt(rideTime / 60f);
        int seconds = Mathf.FloorToInt(rideTime % 60f);
        remainingTime = rideTime;
        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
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
        source.PlayOneShot(acceptridesound);
        timeexpired = false;
        timerRunning = false;
        Debug.Log("Accept Ride clicked");
        mmd.destination = currentPickup;
        isTrip = true;
        int randomindex = Random.Range(0, passenger.Length);
        currentpassengeer = Instantiate(passenger[randomindex], currentPickup.position, currentPickup.rotation);
        arrrowmark.SetActive(true);
        arrrowmark.transform.position =currentpassengeer.transform.position + Vector3.up * 3f;
        destinationMarker.transform.position = currentDrop.position;
        destinationMarker.SetActive(true);
        accept.SetActive(false);
        reject.SetActive(false);
        
    }
    public void rejectride()
    {

        rideInfoPanel.SetActive(false);
        source.PlayOneShot(rejectridesound);
        showrideinfobtn.SetActive(false);
    }
    public void pause()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        Time.timeScale = 0;
        pausepanel.SetActive(true);
        savegame();

    }
    public void resume()
    {
        
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        Time.timeScale = 1;
        pausepanel.SetActive(false);
    }
    public void poweupsopen()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        powerupspanel.SetActive(true);
        powerupsbtn.SetActive(false);
        fuelpowerupstext.text = fuelpowerups.ToString();

        if (fuelpowerups > 0)
        {
            fuelpowerupstext.gameObject.SetActive(true);
            usepowerupsbtn.SetActive(true);
            fuelbuybtn.gameObject.SetActive(false);
        }
        else
        {
            fuelpowerupstext.gameObject.SetActive(false);
            usepowerupsbtn.SetActive(false);
            fuelbuybtn.gameObject.SetActive(true);
        }
    }
    public void powerups()
    {
        if (fuelpowerups <= 0)
        {
            Debug.Log("No fuel power-up available.");
            return;
        }
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        fuelmanager.fm.fuelFill.fillAmount = 1f;
        fuelmanager.fm.fueltext.text = "100%";
        fuelmanager.fm.currentFuel = maxFuel;
        fuelpowerups--;
        PlayerPrefs.SetInt("fuelpowerups", fuelpowerups);
    }
    public void buypowerups()
    {
        if (money < 600)
        {
            Debug.Log("Not enough money!");
            return;
        }

        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);

        money -= 600;
        fuelpowerups++;

        PlayerPrefs.SetFloat("Money", money);
        PlayerPrefs.SetInt("fuelpowerups", fuelpowerups);

        PlayerPrefs.Save();
        powerupspanel.SetActive(false);
        Debug.Log("Fuel power-up purchased!");
    }
    public void closepowerups()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        powerupsbtn.SetActive(true);
        powerupspanel.SetActive (false);
    }
    public void garage()
    {
  
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        Time.timeScale = 1;
        SceneManager.LoadScene(1);
        
    }
    public void hornsounde()
    {
        source.PlayOneShot(horn);
    }
    public void settings()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound); auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        settingspnel.SetActive(true);
        pausepanel.SetActive(false);
        
    }
    public void closesettingspPanel()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound); auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        settingspnel.SetActive(false);
        pausepanel.SetActive(true);
    }
    public void mainmenu()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
    public void showrideinfo()
    {
        rideInfoPanel.SetActive(true);
        hideriddeinfo.SetActive(true);
        source.PlayOneShot(ridepanelsound);

    }
    public void home()
    {
        SceneManager.LoadScene(0);
    }
    public void hiderideinffo()
    {
        rideInfoPanel.SetActive(false);
        hideriddeinfo.SetActive(false);
        source.PlayOneShot(ridepanelsound);
    }
    public void savegame()
    {

        /*  PlayerPrefs.SetFloat("CurrentFuel", currentFuel);
          PlayerPrefs.Save();
          Debug.Log("========== SAVING ==========");
          Debug.Log("currentFuel = " + currentFuel);
          Debug.Log("PlayerPrefs Fuel = " + PlayerPrefs.GetFloat("CurrentFuel"));*/
        Debug.Log("BEFORE SAVE currentFuel = " + fuelmanager.fm.currentFuel);

        PlayerPrefs.SetFloat("CurrentFuel", fuelmanager.fm.currentFuel);
        PlayerPrefs.Save();

        Debug.Log("AFTER SAVE PlayerPrefs Fuel = " +
                  PlayerPrefs.GetFloat("CurrentFuel", -1));

    }

    // Update is called once per frame
    void Update()
    {
        if (currennttaxi == null)
        {
            return;
        }
        if (ccarr == null)
        {
            ccarr = currennttaxi.GetComponent<PrometeoCarController>();
        }
        
        moneytext.text = "$"+Mathf.RoundToInt(money);
        fuelpowerupstext.text=fuelpowerups.ToString();

        // if ((currennttaxi.GetComponent<PrometeoCarController>().throttleButton == null) || currennttaxi.GetComponent<PrometeoCarController>().reverseButton == null || currennttaxi.GetComponent<PrometeoCarController>().turnLeftButton == null || currennttaxi.GetComponent<PrometeoCarController>().turnRightButton == null)
        if (!taxiButtonsWired && ccarr != null)
        {
            ccarr.throttleButton = GameObject.Find("throttle");
            ccarr.reverseButton = GameObject.Find("reverse");
            ccarr.turnLeftButton = GameObject.Find("turnleft");
            ccarr.turnRightButton = GameObject.Find("tturnright");
            ccarr.handbrakeButton = GameObject.Find("haandbrake");

            ccarr.throttlePTI =
      GameObject.Find("throttle").GetComponent<PrometeoTouchInput>();

            ccarr.reversePTI =
                GameObject.Find("reverse").GetComponent<PrometeoTouchInput>();

            ccarr.turnLeftPTI =
                GameObject.Find("turnleft").GetComponent<PrometeoTouchInput>();

            ccarr.turnRightPTI =
                 GameObject.Find("tturnright").GetComponent<PrometeoTouchInput>();

            ccarr.handbrakePTI =
                GameObject.Find("haandbrake").GetComponent<PrometeoTouchInput>();
            ccarr.useTouchControls = true;
             ccarr.touchControlsSetup= true;

            taxiButtonsWired = true;

        }
        if (timerRunning)
        {

            Debug.Log("Timer BEFORE = " + remainingTime);

            remainingTime -= Time.deltaTime;

            Debug.Log("Timer AFTER = " + remainingTime);

            if (remainingTime <= 0)
            {
                remainingTime = 0;
                timerRunning = false;
                timeexpired = true;
            }

            int minutes = Mathf.FloorToInt(remainingTime / 60f);
            int seconds = Mathf.FloorToInt(remainingTime % 60f);

            timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
       
    }
}
