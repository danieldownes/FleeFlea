using UnityEngine;
using System.Collections;

public class AppleAd : MonoBehaviour {

    private UnityEngine.iOS.ADBannerView banner = null;

    void Start()
    {
        #if UNITY_IPHONE
        banner = new UnityEngine.iOS.ADBannerView(UnityEngine.iOS.ADBannerView.Type.Banner, UnityEngine.iOS.ADBannerView.Layout.Top);
        UnityEngine.iOS.ADBannerView.onBannerWasClicked += OnBannerClicked;
        UnityEngine.iOS.ADBannerView.onBannerWasLoaded += OnBannerLoaded;
        #endif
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
        #if UNITY_IPHONE
		if( banner != null)
			banner.visible = true;
        #endif
    }

    public void hideBanner()
    {
        #if UNITY_IPHONE
		if( banner != null)
        	banner.visible = false;
        #endif
    }

}
