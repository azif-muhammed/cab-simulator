using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class intro : MonoBehaviour
{
    public GameObject settingspanel, exitpanel,dailyrewardpanel;
    public int currentDay;
    public bool claimedToday;

    public Button[] claimButtons;
    public Image[] lockImages;

    public Sprite lockSprite;
    public Sprite unlockSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loadDailyReward();
        updateUI();
    }
    public void loadDailyReward()
    {
        currentDay=PlayerPrefs.GetInt("RewardDay", 0);
        string lastClaimDate = PlayerPrefs.GetString("LastRewardDate", "");
        string updateDate = PlayerPrefs.GetString("RewardUpdateDate", "");
        if (string.IsNullOrEmpty(lastClaimDate))
        {
            currentDay = 0;
            claimedToday = false;
            return;
        }
        DateTime lastdate;
        if(!DateTime.TryParse(lastClaimDate, out lastdate))
        {
            currentDay = 0;
            claimedToday = false;
           

            Debug.Log("Invalid reward date. Reset to Day 1.");
            return;
        }
        DateTime today = DateTime.Today;
        string todayString = today.ToString("yyyy-MM-dd");

        if (lastdate == today)
        {
            claimedToday = true;
            Debug.Log("Already claimed today's reward.");
        }
        else if (lastdate == today.AddDays(-1))
        {
            claimedToday = false;
            if (updateDate != todayString)
            {
                currentDay++;

                if (currentDay >= 7)
                {
                    currentDay = 0;
                }

                PlayerPrefs.SetInt("RewardDay", currentDay);
                PlayerPrefs.SetString("RewardUpdateDate", todayString);
                PlayerPrefs.Save();
            }
        }
    
        else
        {
            currentDay = 0;
            claimedToday = false;
            PlayerPrefs.SetInt("RewardDay", 0);
            PlayerPrefs.SetString("RewardUpdateDate", todayString);
            PlayerPrefs.Save();
            Debug.Log("Reward missed. Reset to Day 1.");
        }
    }
    public void updateUI()
    {
        for (int i = 0;i<claimButtons.Length;i++)
        {
            bool iscurrentday = (i == currentDay);
            bool showClaimButton = iscurrentday && !claimedToday;
            claimButtons[i].gameObject.SetActive(showClaimButton);
            lockImages[i].gameObject.SetActive(!showClaimButton);
            if(!showClaimButton)
            {
                if (i <= currentDay)
                {
                    lockImages[i].sprite = unlockSprite;
                }
                else
                {
                    lockImages[i].sprite = lockSprite;
                }
            }
        }
    }
    public void ClaimReward()
    {
        if (claimedToday)
        {
            Debug.Log("Today's reward is already claimed.");
            return;
        }
        float money = PlayerPrefs.GetFloat("Money", 0f);
        if (currentDay == 0)
        {
            // Day 1 reward
            money += 10;
        }
        else if (currentDay == 1)
        {
            // Day 2 reward
            money += 20;
        }
        else if (currentDay == 2)
        {
            // Day 3 reward
            money += 30;
        }
        else if (currentDay == 3)
        {
            // Day 4 reward
            money += 40;
        }
        else if (currentDay == 4)
        {
            // Day 5 reward
           money += 50;
        }
        else if (currentDay == 5)
        {
            // Day 6 reward
          money += 60;
        }
        else if (currentDay == 6)
        {
            int fuelpowerups;
            fuelpowerups = PlayerPrefs.GetInt("fuelpowerups", 0);
            fuelpowerups++;
            PlayerPrefs.SetInt("fuelpowerups", fuelpowerups);
        }


        // Move to next day
       
        PlayerPrefs.SetFloat("Money", money);
        claimedToday = true;
        // Save reward progress
        PlayerPrefs.SetInt("RewardDay", currentDay);

        // Save today's claim date
        PlayerPrefs.SetString(
            "LastRewardDate",
            DateTime.Today.ToString("yyyy-MM-dd")
        );

        // Save money
        

        // Save fuel
        if (fuelmanager.fm != null)
        {
            PlayerPrefs.SetFloat(
                "CurrentFuel",
                fuelmanager.fm.currentFuel
            );
        }

        PlayerPrefs.Save();

        // Refresh UI
        updateUI();

        Debug.Log("Reward claimed. Next Day = " + (currentDay + 1));
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.rewardclaim);
    }
    // Update is called once per frame
    void Update()
    {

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
    public void garagee()
    {
        SceneManager.LoadScene(1);
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
    }
    public void settings()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        settingspanel.SetActive(true);

    }
    public void back()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        settingspanel.SetActive(false);
    }
    public void exit()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        exitpanel.SetActive(true);
    }
    public void confirmexit()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        Application.Quit();
    }
    public void cancelquit()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        exitpanel.SetActive(false );
    }
    public void dailyReward()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);

        loadDailyReward();
        updateUI();

        dailyrewardpanel.SetActive(true);
    }
    public void closereward()
    {
        auiommanaager.am.bgmSource.PlayOneShot(auiommanaager.am.mouseclicksound);
        dailyrewardpanel.SetActive(false ) ;
    }
}

