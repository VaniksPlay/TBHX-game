using System.Collections;
using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Surge appears ONLY in big events and only for 30 seconds, then disappears.
    /// This script triggers the HUD popup.
    /// </summary>
    public class SurgeWindowManager : MonoBehaviour
    {
        public UIHudController hud;
        public float windowSeconds = 30f;

        private Coroutine routine;

        private void Awake()
        {
            if (!hud) hud = FindFirstObjectByType<UIHudController>();
        }

        public void StartSurgeWindow(long initialValue)
        {
            if (routine != null) StopCoroutine(routine);
            routine = StartCoroutine(Run(initialValue));
        }

        private IEnumerator Run(long value)
        {
            if (hud) hud.ShowSurge(value);
            yield return new WaitForSeconds(windowSeconds);
            if (hud) hud.HideSurge();
            routine = null;
        }
    }
}
