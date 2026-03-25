using System.Collections;
using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Rare 3D<->2D mode switch with click + flash.
    /// - Player cannot switch manually.
    /// - Triggered by big event moments / tournament beats.
    /// </summary>
    public class ModeSwitchManager : MonoBehaviour
    {
        [Header("Cameras")]
        public GameObject explore3DCam;
        public GameObject combat2DCam;

        [Header("FX")]
        public CanvasGroup flashOverlay;
        // public AudioSource clickAudio;

        [Header("Timing")]
        public float blackFrameSeconds = 0.05f;
        public float flashSeconds = 0.08f;

        private bool inCombat2D;

        private void Awake()
        {
            SetMode(false);
            if (flashOverlay) flashOverlay.alpha = 0f;
        }

        public void SwitchToCombat2D()
        {
            if (inCombat2D) return;
            StartCoroutine(DoSwitch(true));
        }

        public void SwitchToExplore3D()
        {
            if (!inCombat2D) return;
            StartCoroutine(DoSwitch(false));
        }

        private IEnumerator DoSwitch(bool toCombat2D)
        {
            // if (clickAudio) clickAudio.Play();

            // black frame
            if (flashOverlay)
            {
                flashOverlay.alpha = 1f;
                yield return new WaitForSeconds(blackFrameSeconds);

                // flash
                flashOverlay.alpha = 0f;
                yield return new WaitForSeconds(flashSeconds);
            }
            else
            {
                yield return new WaitForSeconds(blackFrameSeconds + flashSeconds);
            }

            SetMode(toCombat2D);
        }

        private void SetMode(bool combat2D)
        {
            inCombat2D = combat2D;
            if (explore3DCam) explore3DCam.SetActive(!combat2D);
            if (combat2DCam) combat2DCam.SetActive(combat2D);
        }
    }
}
