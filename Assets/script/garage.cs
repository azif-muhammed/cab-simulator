using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class garage : MonoBehaviour
{
    public vehicledata[] vehicles;

    public Transform vehicleSpawnPoint;

    public GameObject currentVehicle,buyButton,selectButton;
    public TMP_Text vehicleNameText;
    public TMP_Text topSpeedText;
    public TMP_Text accelerationText;
    public TMP_Text priceText;
    public TextMeshProUGUI moneyText;
    public bool[] ownedVehicles;
    public float money;

    public int currentIndex=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ownedVehicles = new bool[vehicles.Length];
        for (int i = 0; i < vehicles.Length; i++)
        {
            ownedVehicles[i] = PlayerPrefs.GetInt("Owned_" + i, 0) == 1;
        }
        ownedVehicles[0] = true;
        showTaxi(0);
        money = PlayerPrefs.GetFloat("Money", 0f);
        moneyText.text = "$" + Mathf.RoundToInt(money);
    }
    public void nextTaxi()
    {
        currentIndex++;
        if (currentIndex >= vehicles.Length)
        {
            currentIndex = 0;
        }
        showTaxi(currentIndex);
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
    public void previousTaxi()
    {
        currentIndex--;
        if(currentIndex < 0)
        {
            currentIndex=vehicles.Length-1;
        }
        showTaxi(currentIndex);
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
    public void selectaxi()
    {
        PlayerPrefs.SetInt("SelectedTaxi", currentIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(2);
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
    // Update is called once per frame
    void Update()
    {
       

       
        //moneytext.text=gamemaanager.instance.money.ToString();
    }
    public void BuyButton()
    {
        if (money >= vehicles[currentIndex].price)
        {
            // Buy vehicle
            money -= vehicles[currentIndex].price;

            ownedVehicles[currentIndex]=true;
            buyButton.SetActive(false);
            selectButton.SetActive(true);
            PlayerPrefs.SetInt("Owned_" + currentIndex, 1);
            PlayerPrefs.Save();
            auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.moneybggm);
            Debug.Log("Vehicle Purchased!");
        }
        else
        {
            Debug.Log("Not enough money!");
        }
    }
    public void showTaxi(int index)
    {
/*    for (int i = 0; i < taxis.Length; i++)
        {
            taxis[i].SetActive(false);
            taxis[index].SetActive(true);
        }*/
    if(currentVehicle != null)
        {
            Destroy(currentVehicle);
        }
        currentVehicle = Instantiate(vehicles[index].vehiclePrefab,vehicleSpawnPoint.position,vehicleSpawnPoint.rotation,vehicleSpawnPoint);
        currentVehicle.GetComponent<PrometeoCarController>().enabled = false;
        currentVehicle.GetComponent<carsound>().enabled = false;
        vehicleNameText.text = vehicles[index].vehicleName;
        topSpeedText.text = vehicles[index].topSpeed.ToString("F0") + " km/h";
        accelerationText.text = vehicles[index].acceleration;
        priceText.text = "$" + vehicles[index].price.ToString();

        if (ownedVehicles[currentIndex])
        {
            buyButton.SetActive(false);
            selectButton.SetActive(true);
        }
        else
        {
            buyButton.SetActive(true);
            selectButton.SetActive(false);
        }
    }
    public void start()
    {
        StartCoroutine(loadingsceen());
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
   public IEnumerator loadingsceen()
    {
        SceneManager.LoadScene(2);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(3);
    }
    public void backToIntro()
    {
        SceneManager.LoadScene(0);
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
}
