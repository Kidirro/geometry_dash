using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class UIScript : MonoBehaviour
{
    public GameObject winPAnel;

    int lostCount = 0;
    public static UIScript instance;

    private void Start()
    {
        if (!instance)
        {
            instance = this;
            // Advertisements.Instance.Initialize();
            lostCount = 0;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }


    }


    public void showWinPanel()
    {
        winPAnel.SetActive(true);
    }

    public void hideWinPanel()
    {
        winPAnel.SetActive(false);
    }

    public void NextLevelButton()
    {
        hideWinPanel();
        YG.YG2.saves.NumLevel += 1;
        int n = YG.YG2.saves.NumLevel % SceneManager.sceneCountInBuildSettings;
        if (n == 0) n = 1;
        SceneManager.LoadScene(n);
        
        YG.YG2.SaveProgress();
    }




    public void Restart()
    {
        // Check if ads are allowed for retry
        if (Configs.b_retry == 1 && Configs.CheckTimeShowAds() && Gley.MobileAds.API.IsInterstitialAvailable())
        {
            // Pause the game and show the ad
            Time.timeScale = 0f;

            // Show the interstitial ad (you may want to create a custom method with callback)
            Gley.MobileAds.Internal.MobileAdsTest.Instance.ShowInterstitial();

            // Callback or action after the ad is shown
            Time.timeScale = 1f;  // Resume game time
            Configs.SetStartTime();  // Reset start time

            if (lostCount >= 3)
            {
                lostCount = 0;
                // Optionally show an ad if the player has lost 3 times
            }
            else
            {
                lostCount++;
            }

            // Restart the current level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        else
        {
            // No ad or no ad requirement, just restart the level
            if (lostCount >= 3)
            {
                lostCount = 0;
                // Optionally show an ad after 3 retries
            }
            else
            {
                lostCount++;
            }

            // Restart the current level
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }



}
