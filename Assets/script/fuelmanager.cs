using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class fuelmanager : MonoBehaviour
{
    public Rigidbody taxiRb;
    public static fuelmanager fm;
    public Image fuelFill,fuelfilll1; 
    public float maxFuel = 100f;
    public float currentFuel;
    public float fuelConsumptionRate;
    public TextMeshProUGUI fueltext, fueltext1, currentlitre,fuelneedt,totalfuelcostt;
    public float fuelneed, fuelcost,totalFuelCost;
    public GameObject fuelinnfo,speedmeterimage,rideinfo;
    public float speed;
    public PrometeoCarController carcontroller;
    void Awake()
    {
        fm = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentFuel = PlayerPrefs.GetFloat("CurrentFuel", maxFuel);
        fuelinnfo.SetActive(false);
        // Update fuel UI immediately
        fuelFill.fillAmount = currentFuel / maxFuel;
        fuelfilll1.fillAmount = currentFuel / maxFuel;

        fueltext.text = Mathf.RoundToInt(currentFuel) + "%";
        fueltext1.text = Mathf.RoundToInt(currentFuel) + "%";
        currentlitre.text = Mathf.RoundToInt(currentFuel) + "L/100L";

        Debug.Log("Fuel Loaded = " + currentFuel);

    }

    // Update is called once per frame
    void Update()
    {
        if (taxiRb == null)
        {
            if (gamemaanager.instance.currennttaxi != null)
            {
                taxiRb = gamemaanager.instance.currennttaxi.GetComponent<Rigidbody>();
            }
            return;
        }
        if (carcontroller == null)
        {
            carcontroller=gamemaanager.instance.currennttaxi.GetComponent<PrometeoCarController>();
        }

        
       speed = taxiRb.linearVelocity.magnitude;
        /*Debug.Log(speed+"km/h");*/


        if (speed > 1f)
        {
            currentFuel -= fuelConsumptionRate * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);
            fuelFill.fillAmount = currentFuel / maxFuel;
            fueltext.text= Mathf.RoundToInt(currentFuel) + "%";
           
         //   Debug.Log("Fuel : " + currentFuel);
        }
        else
        {
            Debug.Log("Taxi is stopped");
        }
        fueltext1.text = Mathf.RoundToInt(currentFuel) + "%";
        currentlitre.text = Mathf.RoundToInt(currentFuel) + "L/100L";
        if (currentFuel == 0f)
        {

            stopvehcle();
        }
    }
    /*public void fillFuel()
    {
        if(totalFuelCost<gamemaanager.instance.money)
        {
            currentFuel = maxFuel;
            gamemaanager.instance.money-=totalFuelCost;
        }
      
    }*/
    public void fillFuel()
    {
        if (gamemaanager.instance.money >= totalFuelCost)
        {
            speedmeterimage.SetActive(true);
            rideinfo.SetActive(true);
            currentFuel = maxFuel;
            gamemaanager.instance.money -= totalFuelCost;

            fuelFill.fillAmount = 1f;
            fuelfilll1.fillAmount = 1f;

            fueltext.text = "100%";
            fueltext1.text = "100%";
            currentlitre.text = "100L/100L";

            fuelneedt.text = "0 L";
            totalfuelcostt.text = "$0";
            gamemaanager.instance.source.PlayOneShot(gamemaanager.instance.moneyspendsound);
            fuelinnfo.SetActive(false);
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }
    public void fuelicon()
    {
        fuelinnfo.SetActive(true);
        speedmeterimage.SetActive(false);
        rideinfo.SetActive(false);  
        fuelneed = maxFuel - currentFuel;
        fuelcost = 5f;
        totalFuelCost = fuelneed * fuelcost;
        fuelfilll1.fillAmount = currentFuel / maxFuel;
        fuelneedt.text = Mathf.RoundToInt(fuelneed) + " L";
        totalfuelcostt.text="$"+totalFuelCost.ToString("F1");

    }
    public void cancel()
    {
        fuelinnfo.SetActive(false);
    }

   public void stopvehcle()
    {
        carcontroller.maxSpeed = 0;
        carcontroller.maxReverseSpeed = 0;
        
    }
}
