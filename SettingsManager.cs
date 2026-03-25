using UnityEngine;
using HeroTrust.Core;

namespace HeroTrust.Systems
{
    public class SettingsManager : MonoBehaviour
    {
        public static SettingsManager I;

        [Header("Target")]
        public ThirdPersonController controller;

        // keys
        const string K_LOCK = "st_lock";
        const string K_SX   = "st_sensx";
        const string K_SY   = "st_sensy";
        const string K_OVH  = "st_overhead";

        // defaults
        public bool  defLock = true;
        public float defSensX = 2.0f;
        public float defSensY = 2.0f;
        public float defOverhead = 80f;

        private void Awake()
        {
            if (I != null) { Destroy(gameObject); return; }
            I = this;
            DontDestroyOnLoad(transform.root.gameObject);

            if (!controller) controller = FindFirstObjectByType<ThirdPersonController>();

            LoadAndApply();
        }

        public void LoadAndApply()
        {
            bool  lockCam = PlayerPrefs.GetInt(K_LOCK, defLock ? 1 : 0) == 1;
            float sx      = PlayerPrefs.GetFloat(K_SX, defSensX);
            float sy      = PlayerPrefs.GetFloat(K_SY, defSensY);
            float ovh     = PlayerPrefs.GetFloat(K_OVH, defOverhead);

            Apply(lockCam, sx, sy, ovh, save:false);
        }

        public void Apply(bool lockCam, float sensX, float sensY, float overhead, bool save=true)
        {
            if (!controller) controller = FindFirstObjectByType<ThirdPersonController>();
            if (controller)
            {
                controller.lockCharacterToCamera = lockCam;
                controller.sensX = sensX;
                controller.sensY = sensY;
                controller.overheadStop = overhead;
            }

            if (save)
            {
                PlayerPrefs.SetInt(K_LOCK, lockCam ? 1 : 0);
                PlayerPrefs.SetFloat(K_SX, sensX);
                PlayerPrefs.SetFloat(K_SY, sensY);
                PlayerPrefs.SetFloat(K_OVH, overhead);
                PlayerPrefs.Save();
            }
        }

        public void ResetToDefaults()
        {
            Apply(defLock, defSensX, defSensY, defOverhead, save:true);
        }
    }
}