using TMPro;
using UnityEngine;
using HeroTrust.Core;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Top-right HUD in combat:
    /// - Trust number (formatted)
    /// - Power%
    /// - Surge popup appears only during Fan Demand window (30s)
    /// No labels, just numbers.
    /// </summary>
    public class UIHudController : MonoBehaviour
    {
        [Header("Refs")]
        public TrustManager trustManager;
        public PowerScaler powerScaler;

        [Header("Text")]
        public TMP_Text trustText;
        public TMP_Text powerText;

        [Header("Surge Popup")]
        public GameObject surgePopupRoot;
        public TMP_Text surgeValueText;

        private void Awake()
        {
            if (!trustManager) trustManager = FindFirstObjectByType<TrustManager>();
            if (!powerScaler) powerScaler = FindFirstObjectByType<PowerScaler>();
        }

        private void OnEnable()
{
    if (trustManager)
        trustManager.OnTrustChanged.AddListener(OnTrustChanged);

    Refresh();
}

private void OnDisable()
{
    if (trustManager)
        trustManager.OnTrustChanged.RemoveListener(OnTrustChanged);
}

private void OnTrustChanged(float value)
{
    Refresh();
}

        private void Update()
        {
            // Power updates continuously if you later tie it to buffs; safe to refresh light
            RefreshPowerOnly();
        }

        public void Refresh()
        {
            RefreshTrustOnly();
            RefreshPowerOnly();
        }

        private void RefreshTrustOnly()
        {
            if (!trustText || !trustManager) return;
            trustText.text = TrustFormatter.Format((long)trustManager.Trust);
        }

        private void RefreshPowerOnly()
        {
            if (!powerText || !powerScaler) return;
            powerText.text = $"{Mathf.RoundToInt(powerScaler.PowerPercent)}%";
        }

        public void ShowSurge(long value)
        {
            if (surgePopupRoot) surgePopupRoot.SetActive(true);
            if (surgeValueText) surgeValueText.text = value.ToString();
        }

        public void HideSurge()
        {
            if (surgePopupRoot) surgePopupRoot.SetActive(false);
        }
    }
}
