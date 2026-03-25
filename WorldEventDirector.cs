using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Minimal director to start a big event.
    /// Hook your actual enemy spawns, objectives, and phase logic here.
    /// </summary>
    public class WorldEventDirector : MonoBehaviour
    {
        public SurgeWindowManager surgeWindow;
        public ModeSwitchManager modeSwitch;

        private void Awake()
        {
            if (!surgeWindow) surgeWindow = FindFirstObjectByType<SurgeWindowManager>();
            if (!modeSwitch) modeSwitch = FindFirstObjectByType<ModeSwitchManager>();
        }

        public void StartEvent(string eventId)
        {
            Debug.Log($"[WorldEventDirector] Start event: {eventId}");

            // Example: trigger a surge window (30s) only for big events
            if (surgeWindow) surgeWindow.StartSurgeWindow(initialValue: 120);

            // Example: do a rare 3D->2D switch with click+flash
            if (modeSwitch) modeSwitch.SwitchToCombat2D();
        }
    }
}
