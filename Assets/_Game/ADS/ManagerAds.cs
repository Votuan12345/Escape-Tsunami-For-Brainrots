using AdjustSdk;
using Cysharp.Threading.Tasks;
using Facebook.Unity;
using Firebase.Analytics;
using Gadsme;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using System;
using System.Collections;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#pragma warning disable CS0618 // Type or member is obsolete

public class ManagerAds : MonoBehaviour
{
    public bool isMkt = false;
    public static ManagerAds ins;
    public bool enableAds = true;

    [Header("Advertisement Key")] public string SDK_KEY;

    //ID Banner
    [Header("Banner Options")] public string bannerAdUnitId = "YOUR_ANDROID_BANNER_AD_UNIT_ID";

    public Color colorBanner = new Color(255, 255, 255);

    //ID Interstitial
    [Header("Interstitial Options")] public string interstitialAdUnitId = "YOUR_ANDROID_INTERSTITIAL_AD_UNIT_ID";

    //ID Interstitial
    [Header("RewardedAds Options")] public string rewardedAdsAdUnitId = "YOUR_ANDROID_REWARDEDADS_AD_UNIT_ID";

    [Header("Other")] private bool receivedRewardComplete = false;
    private UnityAction OnInterstitialClosed;
    private UnityAction<bool> OnCompleteRewardMethod;

    public int timeShowAds = 30;
    private bool isAdsShowing = false;
    private bool isShowingOpenAds = false;
    public BannerMrec bannerMrec;

    private void Awake()
    {
        if (ins == null)
        {
            ins = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        InitAds();
        InitFbase();
        InitFaceBook();
        GadsmeSDK.Init();
    }

    public void Start()
    {
        StarCMP_Admob();
    }

    private void InitAds()
    {
        MobileAds.SetiOSAppPauseOnBackground(true);
        MobileAds.RaiseAdEventsOnUnityMainThread = true;
#if UNITY_IOS
        AudienceNetwork.IOSAdSettings.SetAdvertiserTrackingEnabled(true);
#endif
    }

    private void InitLoadAds()
    {
        MobileAds.Initialize(_ =>
        {
            AppStateEventNotifier.AppStateChanged += OnAppStateChanged;
            LoadAppOpenAd();
            LoadBannerMrec();
            HideMrec();
            LoadBannerAd();
            HideBannerAd();
        });
        Debug.Log("ManagerAds MAX Start");
        InitializeMAX();
    }

    private void InitializeMAX()
    {
        MaxSdk.InvokeEventsOnUnityMainThread = true;
        MaxSdk.SetSdkKey(SDK_KEY);
        MaxSdkCallbacks.OnSdkInitializedEvent += _ => { InitEvents(); };
        MaxSdk.InitializeSdk();
    }

    private void LoadAds()
    {
        LoadBanner();
        HideBannerMax();
        LoadInterstitial();
        LoadRewardedAd();
    }


    private void OnBannerAdLoadedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnBannerAdLoadFailedEvent(string adUnitId,
        MaxSdkBase.ErrorInfo errorInfo)
    {
    }

    private void OnBannerAdClickedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnBannerAdExpandedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnBannerAdCollapsedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
    }


    /////////////////////////interstitialAd////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////

    int retryAttemptInterstitialAd;

    public bool IsInterReady;

    private void OnInterstitialLoadedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
        retryAttemptInterstitialAd = 0;
        IsInterReady = true;
    }

    private void OnInterstitialLoadFailedEvent(string adUnitId,
        MaxSdkBase.ErrorInfo errorInfo)
    {
        retryAttemptInterstitialAd++;
        double retryDelay = Math.Pow(2, Math.Min(6, retryAttemptInterstitialAd));
        Invoke(nameof(LoadInterstitial), (float)retryDelay);
    }

    private void OnInterstitialDisplayedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
        Debug.Log("OnInterstitialDisplayedEvent");
    }

    private void OnInterstitialAdFailedToDisplayEvent(
        string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
        MaxSdkBase.AdInfo adInfo)
    {
        //isAdsShowing = false;
        Debug.Log("OnInterstitialAdFailedToDisplayEvent");
        //LoadInterstitial();
    }

    private void OnInterstitialClickedEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnInterstitialHiddenEvent(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
        // Interstitial ad is hidden. Pre-load the next ad.
        LoadInterstitial();
        if (isShowingOpenAds)
        {
            ShowAppOpenAd();
        }

        isAdsShowing = false;
    }


    /////////////////////////RewardedAds////////////////////////////
    ////////////////////////////////////////////////////////////////

    int retryAttemptRewardedAds;

    private void OnRewardedAdLoadedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        retryAttemptRewardedAds = 0;
    }

    private void OnRewardedAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
    {
        retryAttemptRewardedAds++;
        double retryDelay = Math.Pow(2, Math.Min(6, retryAttemptRewardedAds));

        Invoke(nameof(LoadRewardedAd), (float)retryDelay);
    }

    private void OnRewardedAdDisplayedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnRewardedAdFailedToDisplayEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo,
        MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnRewardedAdClickedEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnRewardedAdHiddenEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
    }

    private void OnRewardedAdReceivedRewardEvent(string adUnitId, MaxSdk.Reward reward, MaxSdkBase.AdInfo adInfo)
    {
        receivedRewardComplete = true;
        CompleteRewardedVideo(true);
        LoadRewardedAd();
        if (isShowingOpenAds)
        {
            ShowAppOpenAd();
        }

        isAdsShowing = false;
    }


    private void InitEvents()
    {
        LoadRewardedAd();
        MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += OnRewardedAdLoadedEvent;
        MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnRewardedAdLoadFailedEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnRewardedAdDisplayedEvent;
        MaxSdkCallbacks.Rewarded.OnAdClickedEvent += OnRewardedAdClickedEvent;
        MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRevenueMAXPaidEvent;
        MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnRewardedAdHiddenEvent;
        MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnRewardedAdFailedToDisplayEvent;
        MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnRewardedAdReceivedRewardEvent;

        LoadInterstitial();
        MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += OnInterstitialLoadedEvent;
        MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += OnInterstitialLoadFailedEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += OnInterstitialDisplayedEvent;
        MaxSdkCallbacks.Interstitial.OnAdClickedEvent += OnInterstitialClickedEvent;
        MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += OnInterstitialHiddenEvent;
        MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += OnInterstitialAdFailedToDisplayEvent;
        MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnRevenueMAXPaidEvent;

        MaxSdk.CreateBanner(bannerAdUnitId, MaxSdkBase.BannerPosition.BottomCenter);

        MaxSdk.SetBannerBackgroundColor(bannerAdUnitId, colorBanner);
        MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerAdLoadedEvent;
        MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerAdLoadFailedEvent;
        MaxSdkCallbacks.Banner.OnAdClickedEvent += OnBannerAdClickedEvent;
        MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnRevenueMAXPaidEvent;
        MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerAdExpandedEvent;
        MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerAdCollapsedEvent;
        LoadBanner();
        MaxSdk.HideBanner(bannerAdUnitId);
    }


    private void LoadInterstitial()
    {
        MaxSdk.LoadInterstitial(interstitialAdUnitId);
    }

    public void ShowInterstitial(UnityAction callback = null)
    {
        if (MaxSdk.IsInterstitialReady(interstitialAdUnitId))
        {
            MaxSdk.ShowInterstitial(interstitialAdUnitId);
            isAdsShowing = true;
            OnInterstitialClosed = callback;
            FirebaseAnalytics.LogEvent("SHOW_INTER");
        }
        else
        {
            LoadInterstitial();
        }
    }

    private bool IsRewardedAdReady()
    {
        return MaxSdk.IsRewardedAdReady(rewardedAdsAdUnitId);
    }

    private void LoadRewardedAd()
    {
        MaxSdk.LoadRewardedAd(rewardedAdsAdUnitId);
    }

    public void ShowRewarded(UnityAction<bool> callback = null)
    {
        if (IsRewardedAdReady())
        {
            receivedRewardComplete = false;
            OnCompleteRewardMethod = callback;
            MaxSdk.ShowRewardedAd(rewardedAdsAdUnitId);
            isAdsShowing = true;
            FirebaseAnalytics.LogEvent("SHOW_REWARDED");
        }
        else
        {
            LoadRewardedAd();
        }
    }

    void CompleteRewardedVideo(bool canAction)
    {
        if (OnCompleteRewardMethod != null)
        {
            OnCompleteRewardMethod(canAction);
            OnCompleteRewardMethod = null;
        }
    }

    public void LoadBanner()
    {
        Debug.Log("Load Banner");
        MaxSdk.LoadBanner(bannerAdUnitId);
    }

    private bool isBannerMaxShowed = false;
    
    public void ShowBannerMax()
    {
        isBannerMaxShowed = true;
        MaxSdk.ShowBanner(bannerAdUnitId);
    }

    public void HideBannerMax()
    {
        isBannerMaxShowed = false;
        MaxSdk.HideBanner(bannerAdUnitId);
    }

    public void ShowBanner()
    {
        if (isBannerCollapLoaded)
        {
            ShowBannerAd();
            if (isBannerMaxShowed)
            {
                HideBannerMax();
            }
        }
        else
        {
            ShowBannerMax();
            if (bannerCollapsibleShowed)
            {
                HideBannerAd();
            }
        }
    }

    public void HideBanner()
    {
        if (isBannerCollapLoaded)
        {
            if(bannerCollapsibleShowed) HideBannerAd();
        }
        else
        {
            if(isBannerMaxShowed) HideBannerMax();
        }
    }

    public void DestroyBanner()
    {
        MaxSdk.DestroyBanner(bannerAdUnitId);
    }

    #region Rev MAX to Firebase && Adjust

    private void OnRevenueMAXPaidEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        // Ad revenue paid. Use this callback to track user revenue.
        SendRevenueMAXToAdjust(adUnitId, adInfo);
        SendRevenueMAXToFirebase(adUnitId, adInfo);
    }

    void SendRevenueMAXToAdjust(string adUnitId, MaxSdkBase.AdInfo adInfo)
    {
        if (adInfo == null) return;
        if (adInfo.Revenue < 0) return;
        var adRevenue = new AdjustAdRevenue("applovin_max_sdk");
        adRevenue.SetRevenue(adInfo.Revenue, "USD");
        adRevenue.AdRevenueNetwork = adInfo.NetworkName;
        adRevenue.AdRevenueUnit = adInfo.AdUnitIdentifier;
        adRevenue.AdRevenuePlacement = adInfo.Placement;
        Adjust.TrackAdRevenue(adRevenue);
        Debug.Log($"Ad MAX revenue: {adRevenue}");
    }

    private void SendRevenueMAXToFirebase(string adUnitId,
        MaxSdkBase.AdInfo adInfo)
    {
        if (adInfo == null) return;
        if (adInfo.Revenue < 0) return;

        Firebase.Analytics.Parameter[] adParameters =
        {
            new Firebase.Analytics.Parameter("ad_platform", "Applovin"),
            new Firebase.Analytics.Parameter("ad_source", adInfo.NetworkName),
            new Firebase.Analytics.Parameter("ad_unit_name", adInfo.AdUnitIdentifier),
            new Firebase.Analytics.Parameter("ad_format", adInfo.AdFormat),
            new Firebase.Analytics.Parameter("currency", "USD"),
            new Firebase.Analytics.Parameter("value", adInfo.Revenue)
        };
        FirebaseAnalytics.LogEvent("ad_impression", adParameters);
        Debug.Log($"MAX To Firebase revenue: {adInfo.Revenue}");
    }

    #endregion

    #region =============== EVENT ADREVENUE ADMOD=================

    public void SendRevenueAdmob(AdValue args)
    {
        SendRevenueAdmodToAdjust(args);
        SendRevenueAdmodToFirebase(args);
    }

    public void SendRevenueAdmodToAdjust(AdValue args)
    {
        if (args == null) return;
        double value = args.Value * 0.000001f;
        AdjustAdRevenue adRevenue = new AdjustAdRevenue("admob_sdk");
        adRevenue.SetRevenue(value, "USD");
        Adjust.TrackAdRevenue(adRevenue);
        Debug.Log($"Admob to Adjust revenue: {adRevenue}");
    }

    public void SendRevenueAdmodToFirebase(AdValue args)
    {
        if (args == null) return;
        double value = args.Value * 0.000001f;

        Firebase.Analytics.Parameter[] adParameters =
        {
            new Firebase.Analytics.Parameter("ad_source", "admob"),
            new Firebase.Analytics.Parameter("ad_format", "app_open"),
            new Firebase.Analytics.Parameter("currency", "USD"),
            new Firebase.Analytics.Parameter("value", value)
        };
        FirebaseAnalytics.LogEvent("ad_impression", adParameters);
        Debug.Log($"Admob to Firebase revenue: {value}");
    }

    #endregion

    #region OPEN ADS

    //-------------------------------OPEN ADS----------------------------------------

    [Header("App Open Ads")]
    // These ad units are configured to always serve test ads.
    public string _adUnitId = "ca-app-pub-3940256099942544/9257395921";

    private AppOpenAd appOpenAd;

    private void OnDestroy()
    {
        // Always unlisten to events when complete.
        AppStateEventNotifier.AppStateChanged -= OnAppStateChanged;
    }

    public bool IsAdAvailable()
    {
        if (appOpenAd != null && appOpenAd.CanShowAd())
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// Loads the app open ad.
    /// </summary>
    public void LoadAppOpenAd()
    {
        // Clean up the old ad before loading a new one.
        if (appOpenAd != null)
        {
            appOpenAd.Destroy();
            appOpenAd = null;
        }

        Debug.Log("Loading the app open ad.");

        // Create our request used to load the ad.
        var adRequest = new AdRequest();

        // send the request to load the ad.
        AppOpenAd.Load(_adUnitId, adRequest,
            (AppOpenAd ad, LoadAdError error) =>
            {
                // if error is not null, the load request failed.
                if (error != null || ad == null)
                {
                    Debug.LogError("app open ad failed to load an ad " +
                                   "with error : " + error);
                    return;
                }

                Debug.Log("App open ad loaded with response : "
                          + ad.GetResponseInfo());

                appOpenAd = ad;
                RegisterEventHandlers(ad);
            });
    }

    private int countLoadOpenAds = 0;

    private void ReLoadOpenAds()
    {
        if (countLoadOpenAds < 11)
        {
            countLoadOpenAds++;
            LoadAppOpenAd();
        }
    }

    private void RegisterEventHandlers(AppOpenAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            //Debug.Log(String.Format("App open ad paid {0} {1}.",
            //    adValue.Value,
            //    adValue.CurrencyCode));
            SendRevenueAdmob(adValue);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () => { Debug.Log("App open ad recorded an impression."); };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () => { Debug.Log("App open ad was clicked."); };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () => { Debug.Log("App open ad full screen content opened."); };

        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("App open ad full screen content closed.");
            LoadAppOpenAd();
            isShowingOpenAds = false;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Loading")
            {
                ShowBanner();
            }
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("App open ad failed to open full screen content " +
                           "with error : " + error);
            ReLoadOpenAds();
            isShowingOpenAds = false;
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Loading")
            {
                ShowBanner();
            }
        };
    }

    private void OnAppStateChanged(AppState state)
    {
        Debug.Log("App State changed to : " + state);

        // if the app is Foregrounded and the ad is available, show it.
        if (state == AppState.Foreground)
        {
            isShowingOpenAds = true;
            if (!isAdsShowing)
            {
                ShowAppOpenAd();
            }
        }
    }

    public void ShowAppOpenAd()
    {
        if (IsAdAvailable())
        {
            Debug.Log("Showing app open ad.");
            appOpenAd.Show();
            HideBanner();
        }
        else
        {
            Debug.LogError("App open ad is not ready yet.");
            LoadAppOpenAd();
        }
    }

    #endregion

    #region Collapsible Banner
    private bool bannerCollapsibleShowed = false;
    
    public string _bannerAdUnitId = "ca-app-pub-3940256099942544/9257395921";
    private bool isBannerCollapLoaded = false;
    BannerView bannerView;

    public void CreateBannerView()
    {
        Debug.Log("Creating banner view");

        // If we already have a banner, destroy the old one.
        if (bannerView != null)
        {
            Debug.Log("Destroy banner view");
            DestroyBannerView();
        }

        AdSize adaptiveSize =
            AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);

        bannerView = new BannerView(_bannerAdUnitId, adaptiveSize, AdPosition.Bottom);
        ListenToAdEvents();
    }

    public void LoadBannerAd()
    {
        if (bannerView == null)
        {
            CreateBannerView();
        }

        // create our request used to load the ad.
        var adRequest = new AdRequest();

        adRequest.Extras.Add("collapsible", "bottom");

        // send the request to load the ad.
        Debug.Log("Loading banner ad.");
        bannerView.LoadAd(adRequest);
    }

    public void ShowBannerAd()
    {
        if (bannerView != null)
        {
            bannerCollapsibleShowed = true;
            bannerView.Show();
        }
    }

    public void HideBannerAd()
    {
        if (bannerView != null)
        {
            bannerCollapsibleShowed = false;
            bannerView.Hide();
        }
    }

    private int bannerAdLoadCount = 0;

    /// <summary>
    /// listen to events the banner view may raise.
    /// </summary>
    private void ListenToAdEvents()
    {
        // Raised when an ad is loaded into the banner view.
        bannerView.OnBannerAdLoaded += () =>
        {
            bannerAdLoadCount = 0;
            isBannerCollapLoaded = true;
            Debug.Log("Banner view loaded an ad with response : "
                      + bannerView.GetResponseInfo());
            Debug.LogFormat("Ad Height: {0}, width: {1}",
                bannerView.GetHeightInPixels(),
                bannerView.GetWidthInPixels());
        };
        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            bannerAdLoadCount++;
            isBannerCollapLoaded = false;
            if (bannerAdLoadCount < 5)
            {
                LoadBannerAd();
            }

            Debug.LogError("Banner view failed to load an ad with error : "
                           + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) => { SendRevenueAdmob(adValue); };
        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () => { Debug.Log("Banner view recorded an impression."); };
        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () => { Debug.Log("Banner view was clicked."); };
        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () => { Debug.Log("Banner view full screen content opened."); };
        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            isBannerCollapLoaded = false;
            Debug.Log("Banner view full screen content closed.");
        };
    }

    public void DestroyBannerView()
    {
        if (bannerView != null)
        {
            Debug.Log("Destroying banner view.");
            bannerView.Destroy();
            bannerView = null;
        }
    }

    #endregion

    #region Mrec Banner

    void LoadBannerMrec()
    {
        bannerMrec.LoadAds();
    }

    public void HideMrec()
    {
        bannerMrec.HideMrec();
    }

    public void ShowMrec()
    {
        bannerMrec.ShowMrec();
    }

    #endregion


    #region CMP Admob

    void StarCMP_Admob() // Chay CMP khi bat dau game
    {
        Debug.LogError("CMP: START :isCMPConsent: " + isCMPConsent());
        InitLoadAds();
        if (isCMPConsent())
        {
            MaxSdk.SetHasUserConsent(true);
        }
        else
        {
            ResetCMP_Admob();
        }
    }

    public void ResetCMP_Admob() // Show CMP 
    {
        ConsentInformation.Reset();
        ConsentRequestParameters request = new ConsentRequestParameters
        {
            TagForUnderAgeOfConsent = false,
        };
        ConsentInformation.Update(request, OnConsentInfoUpdated);
    }

    private void OnConsentInfoUpdated(FormError consentError)
    {
        if (consentError != null)
        {
            // Handle the error.
            MaxSdk.SetHasUserConsent(true);
            LoadAds();
            Debug.LogError(consentError);
            return;
        }

        Time.timeScale = 0;
        // If the error is null, the consent information state was updated.
        // You are now ready to check if a form is available.
        ConsentForm.LoadAndShowConsentFormIfRequired((FormError formError) =>
        {
            if (formError != null)
            {
                Time.timeScale = 1;
                // Consent gathering failed.
                MaxSdk.SetHasUserConsent(true);
                LoadAds();
                Debug.LogError(consentError);
                return;
            }

            // Consent has been gathered.
            if (ConsentInformation
                .CanRequestAds()) // Ham nay chi dam bao la da hoan thanh dc CMP
            {
                Debug.LogError("CMP: START 03 : " + isCMPConsent());
                if (isCMPConsent())
                {
                    MaxSdk.SetHasUserConsent(true);
                }
                else
                {
                    MaxSdk.SetHasUserConsent(false);
                }
            }
            else
            {
                MaxSdk.SetHasUserConsent(false);
            }

            Time.timeScale = 1;
            LoadAds();
        });
    }

    private bool isCMPConsent()
    {
        var CMPString = "";
        switch (Application.platform)
        {
            case RuntimePlatform.Android:
                CMPString =
                    GT.Utils.PlayerPrefsNative.GetString("IABTCF_AddtlConsent",
                        "");
                break;
            case RuntimePlatform.IPhonePlayer:
                CMPString = PlayerPrefs.GetString("IABTCF_AddtlConsent", "");
                break;
            default:
                return true;
        }

        Debug.LogError("CMPString: " + CMPString);
        return CMPString.Contains("2878") || CMPString.Length >= 4;
    }

    #endregion

    #region Init Firebase

    private void InitFbase()
    {
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                // Create and hold a reference to your FirebaseApp,
                // where app is a Firebase.FirebaseApp property of your application class.
                //   app = Firebase.FirebaseApp.DefaultInstance;

                // Set a flag here to indicate whether Firebase is ready to use by your app.
            }
            else
            {
                UnityEngine.Debug.LogError(System.String.Format(
                    "Could not resolve all Firebase dependencies: {0}",
                    dependencyStatus));
                // Firebase Unity SDK is not safe to use here.
            }
        });
    }

    #endregion

    #region Init Facebook SDK
    
    private void InitFaceBook()
    {
        if (!FB.IsInitialized)
        {
            // Initialize the Facebook SDK
            FB.Init(InitCallback, OnHideUnity);
        }
        else
        {
            // Already initialized, signal an app activation App Event
            FB.ActivateApp();
        }
    }
    
    private void InitCallback()
    {
        if (FB.IsInitialized)
        {
            // Signal an app activation App Event
            FB.ActivateApp();
            // Continue with Facebook SDK
            // ...
        }
        else
        {
            Debug.Log("Failed to Initialize the Facebook SDK");
        }
    }
    
    private void OnHideUnity(bool isGameShown)
    {
        if (!isGameShown)
        {
            // Pause the game - we will need to hide
            Time.timeScale = 0;
        }
        else
        {
            // Resume the game - we're getting focus again
            Time.timeScale = 1;
        }
    }
    
    #endregion
}