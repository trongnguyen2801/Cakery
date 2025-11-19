using System;
using Popup;
using UnityEngine;

public class AdvertisementManager : MonoSingleton<AdvertisementManager>
{

    public void ShowAppOpenAd(Action onAdCloseEvent = null, Action onAdFailEvent = null)
    {
            onAdCloseEvent?.Invoke();
    }

    public void ShowInterstitialAd(Action onAdCloseEvent = null, Action onAdSuccessEvent = null,
        Action onAdFailEvent = null)
    {
            onAdCloseEvent?.Invoke();
            onAdSuccessEvent?.Invoke();
    }

    public void ShowRewardedAd(Action onAdSuccessEvent, Action onAdFailEvent = null)
    {
        onAdSuccessEvent?.Invoke();
    }

    public void ShowRewardedInterstitialAd(Action onAdCloseEvent = null, Action onAdSuccessEvent = null,
        Action onAdFailEvent = null)
    {
        onAdCloseEvent?.Invoke();
        onAdSuccessEvent?.Invoke();
    }

    public void ShowBannerAd()
    {
    }

    public void HideBannerAd()
    {
    }

    public void ShowMrecAdAtBottom()
    {
    }

    public void ShowMrecAdOverBanner()
    {
    }

    public void HideMrecAd()
    {
    }


    public bool IsBannerAdShowing()
    {
        return true;
    }

    public static float GetRemainingFreeAdsTime()
    {
        if (string.IsNullOrEmpty(PlayerData.current.removeAds1dExpiredTime)) return 0f;
        var dateTime = DateTimeUtility.Get(PlayerData.current.removeAds1dExpiredTime);
        var duration = (float)(dateTime - DateTimeUtility.GetNow()).TotalSeconds;
        return Mathf.Max(duration, 0f);
    }

    public static bool IsFreeAdsTime()
    {
        return true;
    }

    public void OnPopupShow()
    {
    }

    public void OnPopupHide()
    {
        HideMrecAd();
        ShowBannerAd();
    }
}