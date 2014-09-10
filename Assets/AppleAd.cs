using UnityEngine;
using System.Collections;

public class AppleAd : MonoBehaviour {

    private ADBannerView banner = null;

    void Start()
    {
        banner = new ADBannerView(ADBannerView.Type.Banner, ADBannerView.Layout.Top);
        ADBannerView.onBannerWasClicked += OnBannerClicked;
        ADBannerView.onBannerWasLoaded += OnBannerLoaded;
    }
    void OnBannerClicked()
    {
        Debug.Log("ADBannerView Clicked!\n");
    }
    void OnBannerLoaded()
    {
        Debug.Log("ADBannerView Loaded!\n");
    }

    public void showBanner()
    {
        Debug.Log("ADBannerView Show!\n");
        banner.visible = true;
    }

}
