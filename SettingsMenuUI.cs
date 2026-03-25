using UnityEngine;
using UnityEngine.UI;

namespace HeroTrust.Systems
{
    public class SettingsMenuUI : MonoBehaviour
    {
        [Header("UI")]
        public GameObject settingsPanel;

        public Toggle toggleLock;
        public Slider sliderSensX;
        public Slider sliderSensY;
        public Slider sliderOverhead;

        [Header("Optional links")]
        public MainMenuUI mainMenu; // можно оставить пустым, найдёт сам

        private void Awake()
        {
            if (!mainMenu) mainMenu = FindFirstObjectByType<MainMenuUI>();
        }

        public void SyncFromCurrent()
        {
            var sm = SettingsManager.I;
            if (sm == null) return;
            if (sm.controller == null) sm.controller = FindFirstObjectByType<HeroTrust.Core.ThirdPersonController>();
            if (sm.controller == null) return;

            if (toggleLock) toggleLock.isOn = sm.controller.lockCharacterToCamera;
            if (sliderSensX) sliderSensX.value = sm.controller.sensX;
            if (sliderSensY) sliderSensY.value = sm.controller.sensY;
            if (sliderOverhead) sliderOverhead.value = sm.controller.overheadStop;
        }

        public void Apply()
        {
            var sm = SettingsManager.I;
            if (sm == null) return;

            sm.Apply(
                toggleLock ? toggleLock.isOn : true,
                sliderSensX ? sliderSensX.value : 2f,
                sliderSensY ? sliderSensY.value : 2f,
                sliderOverhead ? sliderOverhead.value : 80f,
                save: true
            );
        }

        public void ResetDefaults()
        {
            var sm = SettingsManager.I;
            if (sm == null) return;

            sm.ResetToDefaults();
            SyncFromCurrent();
        }

        public void BackToMainMenu()
        {
            if (!mainMenu) mainMenu = FindFirstObjectByType<MainMenuUI>();
            if (mainMenu) mainMenu.ShowMain();
        }
    }
}