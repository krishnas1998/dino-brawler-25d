using System;
using System.Collections;
using UnityEngine;

#if ADMOB_SDK_INSTALLED
using GoogleMobileAds.Api;
#endif

namespace DinoBrawler.Monetization
{
    /// <summary>
    /// Rewarded-first Google AdMob wrapper with built-in Editor Mock Mode and all-ages
    /// Play Store Families compliance (MaxAdContentRating.G + non-personalized ad requests).
    /// Add scripting define ADMOB_SDK_INSTALLED after importing the Google Mobile Ads Unity package.
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        public static AdManager Instance { get; private set; }

        [Header("Rewarded Ad Unit IDs (Google Test IDs by Default)")]
        [SerializeField] private string androidReviveAdUnitId = "ca-app-pub-3940256099942544/5224354917";
        [SerializeField] private string androidDoubleCoinsAdUnitId = "ca-app-pub-3940256099942544/5224354917";

        [Header("Editor Mock Mode")]
        [SerializeField] private bool mockAdsInEditor = true;
        [SerializeField] private float mockAdDurationSeconds = 0.75f;

        [Header("All-Ages Compliance")]
        [SerializeField] private bool tagForChildDirectedTreatment = true;
        [SerializeField] private bool nonPersonalizedAdsOnly = true;

        public bool IsInitialized { get; private set; }

#if ADMOB_SDK_INSTALLED
        private RewardedAd _reviveAd;
        private RewardedAd _doubleCoinsAd;
#endif

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }

        private void Initialize()
        {
#if ADMOB_SDK_INSTALLED && !UNITY_EDITOR
            RequestConfiguration config = new RequestConfiguration
            {
                MaxAdContentRating = MaxAdContentRating.G,
                TagForChildDirectedTreatment = tagForChildDirectedTreatment
                    ? TagForChildDirectedTreatment.True
                    : TagForChildDirectedTreatment.Unspecified
            };
            MobileAds.SetRequestConfiguration(config);

            MobileAds.Initialize(_ =>
            {
                IsInitialized = true;
                LoadRewardedAd(androidReviveAdUnitId, isRevive: true);
                LoadRewardedAd(androidDoubleCoinsAdUnitId, isRevive: false);
            });
#else
            IsInitialized = true;
            Debug.Log("[AdManager] Running in Editor/Mock mode (no live ads requested).");
#endif
        }

        public bool IsReviveAdReady()
        {
#if ADMOB_SDK_INSTALLED && !UNITY_EDITOR
            return _reviveAd != null && _reviveAd.CanShowAd();
#else
            return mockAdsInEditor;
#endif
        }

        public bool IsDoubleCoinsAdReady()
        {
#if ADMOB_SDK_INSTALLED && !UNITY_EDITOR
            return _doubleCoinsAd != null && _doubleCoinsAd.CanShowAd();
#else
            return mockAdsInEditor;
#endif
        }

        public void ShowReviveRewardedAd(Action onRewardEarned, Action onClosedOrFailed)
        {
#if ADMOB_SDK_INSTALLED && !UNITY_EDITOR
            ShowLiveRewardedAd(_reviveAd, androidReviveAdUnitId, isRevive: true, onRewardEarned, onClosedOrFailed);
#else
            StartCoroutine(MockAdRoutine("Revive Continue", onRewardEarned, onClosedOrFailed));
#endif
        }

        public void ShowDoubleCoinsRewardedAd(Action onRewardEarned, Action onClosedOrFailed)
        {
#if ADMOB_SDK_INSTALLED && !UNITY_EDITOR
            ShowLiveRewardedAd(_doubleCoinsAd, androidDoubleCoinsAdUnitId, isRevive: false, onRewardEarned, onClosedOrFailed);
#else
            StartCoroutine(MockAdRoutine("2x Coins", onRewardEarned, onClosedOrFailed));
#endif
        }

        private IEnumerator MockAdRoutine(string label, Action onRewardEarned, Action onClosedOrFailed)
        {
            if (!mockAdsInEditor)
            {
                onClosedOrFailed?.Invoke();
                yield break;
            }

            Debug.Log($"[AdManager Mock] Showing rewarded ad: {label}");
            yield return new WaitForSecondsRealtime(mockAdDurationSeconds);
            Debug.Log($"[AdManager Mock] Reward granted: {label}");
            onRewardEarned?.Invoke();
        }

#if ADMOB_SDK_INSTALLED
        private AdRequest BuildCompliantAdRequest()
        {
            AdRequest request = new AdRequest();
            if (nonPersonalizedAdsOnly)
            {
                request.Extras.Add("npa", "1");
            }
            return request;
        }

        private void LoadRewardedAd(string adUnitId, bool isRevive)
        {
            RewardedAd.Load(adUnitId, BuildCompliantAdRequest(), (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null || ad == null)
                {
                    Debug.LogWarning($"[AdManager] Failed to load rewarded ad: {error?.GetMessage()}");
                    return;
                }

                if (isRevive)
                {
                    _reviveAd?.Destroy();
                    _reviveAd = ad;
                }
                else
                {
                    _doubleCoinsAd?.Destroy();
                    _doubleCoinsAd = ad;
                }
            });
        }

        private void ShowLiveRewardedAd(RewardedAd ad, string reloadUnitId, bool isRevive, Action onRewardEarned, Action onClosedOrFailed)
        {
            if (ad == null || !ad.CanShowAd())
            {
                onClosedOrFailed?.Invoke();
                LoadRewardedAd(reloadUnitId, isRevive);
                return;
            }

            bool rewardEarned = false;
            ad.OnAdFullScreenContentClosed += () =>
            {
                if (!rewardEarned)
                {
                    onClosedOrFailed?.Invoke();
                }
                LoadRewardedAd(reloadUnitId, isRevive);
            };

            ad.Show(_ =>
            {
                rewardEarned = true;
                onRewardEarned?.Invoke();
            });
        }
#endif
    }
}
