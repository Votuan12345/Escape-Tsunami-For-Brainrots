using Cysharp.Threading.Tasks;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BannerMrec : MonoBehaviour
{
    BannerView _bannerView;
    // These ad units are configured to always serve test ads.
    public string _adUnitId = "ca-app-pub-3940256099942544/6300978111";

    int xPosition, yPosition;

    public void CreateBannerView()
    {
        Debug.Log("Creating banner view");

        AdSize adSize = AdSize.MediumRectangle;
        float pxAdsHeight = dpToPx(adSize.Height);
        float pxAdsWidth = dpToPx(adSize.Width);
        float offsetUpPx = dpToPx(0);

        yPosition = (int)ConvertPixelsToDP(Screen.height / 2 - pxAdsHeight / 2 - offsetUpPx);
        xPosition = (int)ConvertPixelsToDP(90);

        _bannerView = new BannerView(_adUnitId, adSize, xPosition, yPosition);

        ListenToAdEvents();
    }

    public void LoadAds()
    {
        if (_bannerView == null)
        {
            CreateBannerView();
        }

        var adrequest = new AdRequest();
        _bannerView.LoadAd(adrequest);

    }

    private float ConvertPixelsToDP(float pixels)
    {
        return pixels / (Screen.dpi / 160);
    }

    float dpToPx(float dp)
    {
        return dp * Screen.dpi / 160;
    }

    public void HideMrec()
    {
        _bannerView.Hide();
    }

    public void ShowMrec()
    {
        if (_bannerView == null)
        {
            Debug.Log("Mrec null");
            LoadAds();
        }
        else
        {
            _bannerView.Show();
            Debug.Log("Show Mrec" + xPosition + " " + yPosition);
        }
    }

    private void ListenToAdEvents()
    {
        // Raised when an ad is loaded into the banner view.
        _bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                + _bannerView.GetResponseInfo());
            Debug.Log($"Banner Position: x={xPosition}, y={yPosition}");
        };
        // Raised when an ad fails to load into the banner view.
        _bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : "
                + error);
        };
        // Raised when the ad is estimated to have earned money.
        _bannerView.OnAdPaid += (AdValue adValue) =>
        {
            ManagerAds.ins.SendRevenueAdmob(adValue);
            Debug.Log(String.Format("Banner view paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
            //Thêm code bắn rev adjust,firebase tại đây
        };
        // Raised when an impression is recorded for an ad.
        _bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        _bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        _bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        _bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }
}
