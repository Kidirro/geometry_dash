using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Gley.MobileAds; // still needed for banner enums etc.
using UnityEngine.Events;

public class MenuScript : MonoBehaviour
{
    public GameObject SettingPanel;
    public Slider MusicSlider, VfxSlider;

    private void Awake()
    {
        //Gley.MobileAds.Internal.MobileAdsTest.Instance.ShawBanner(); // Initialize and show if needed
        if (Configs.is_banner == 1)
        {
            //Gley.MobileAds.Internal.MobileAdsTest.Instance.HideBanner();
        }
    }

    private void Start()
    {
        if (Configs.is_banner == 1)
        {
            //Gley.MobileAds.Internal.MobileAdsTest.Instance.ShawBanner();
        }

        MusicSlider.value = PlayerPrefs.GetFloat("MusicSlider", .5f);
        VfxSlider.value = PlayerPrefs.GetFloat("VfxSlider", .5f);

        MusicSlider.onValueChanged.AddListener(delegate { musicSlideFunction(); });
        VfxSlider.onValueChanged.AddListener(delegate { vfxSlideFunction(); });
    }

    void musicSlideFunction()
    {
        PlayerPrefs.SetFloat("MusicSlider", MusicSlider.value);
    }

    void vfxSlideFunction()
    {
        PlayerPrefs.SetFloat("VfxSlider", VfxSlider.value);
    }

    public void StartBtn()
    {
        int n = YG.YG2.saves.NumLevel % SceneManager.sceneCountInBuildSettings;
        if (n == 0) n = 1;
        SceneManager.LoadScene(n);
    }



    public void ShowSettings()
    {
        SettingPanel.SetActive(true);
    }

    public void HideSettings()
    {
        SettingPanel.SetActive(false);
    }
}
