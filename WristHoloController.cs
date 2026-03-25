using TMPro;
using UnityEngine;
using System.Collections;
using HeroTrust.Core;

namespace HeroTrust.Systems
{
    public class WristHoloController : MonoBehaviour
    {
        [Header("Refs")]
        public TrustManager trustManager;
        public TMP_Text holoText;
        public GameObject holoRoot;

        [Header("Settings")]
        public Vector3 localOffsetMeters = new Vector3(0, 0, 0.005f);
        public bool toggleMode = true;

        private bool isShown;
        private CanvasGroup canvasGroup;

        private void Awake()
        {
            if (!trustManager)
                trustManager = FindFirstObjectByType<TrustManager>();

            if (holoRoot)
            {
                canvasGroup = holoRoot.GetComponent<CanvasGroup>();
                if (!canvasGroup)
                    canvasGroup = holoRoot.AddComponent<CanvasGroup>();

                holoRoot.transform.localPosition = localOffsetMeters;
            }

            SetVisible(false, true);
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

        public void OnInspectToggle()
        {
            if (!toggleMode) return;
            SetVisible(!isShown);
        }

        public void OnInspectHold(bool held)
        {
            if (toggleMode) return;
            SetVisible(held);
        }

        private void SetVisible(bool visible, bool instant = false)
        {
            isShown = visible;

            if (!holoRoot) return;

            if (instant)
            {
                holoRoot.SetActive(visible);
                if (canvasGroup) canvasGroup.alpha = visible ? 1f : 0f;
                return;
            }

            StopAllCoroutines();
            StartCoroutine(Fade(visible));
        }

        private IEnumerator Fade(bool show)
        {
            if (!holoRoot) yield break;

            holoRoot.SetActive(true);

            float t = 0f;
            float duration = 0.2f;

            float start = canvasGroup ? canvasGroup.alpha : (show ? 0f : 1f);
            float target = show ? 1f : 0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float k = t / duration;

                if (canvasGroup)
                    canvasGroup.alpha = Mathf.Lerp(start, target, k);

                yield return null;
            }

            if (canvasGroup)
                canvasGroup.alpha = target;

            if (!show)
                holoRoot.SetActive(false);
        }

        private void Refresh()
        {
            if (!holoText || !trustManager) return;

            holoText.text = TrustFormatter.Format((long)trustManager.Trust);
        }
    }
}