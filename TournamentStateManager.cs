using System.Collections;
using UnityEngine;

namespace HeroTrust.Tournament
{
    public class TournamentStateManager : MonoBehaviour
    {
        public float checkInSeconds = 30f;
        public CheckInManager checkInManager;
        public LiftManager liftManager;

        private void Awake()
        {
            if (!checkInManager) checkInManager = FindFirstObjectByType<CheckInManager>();
            if (!liftManager) liftManager = FindFirstObjectByType<LiftManager>();
        }

        private void Start()
        {
            StartCoroutine(Run());
        }

        private IEnumerator Run()
        {
            // Wait for check-in window
            yield return new WaitForSeconds(checkInSeconds);

            var checkedIn = checkInManager ? checkInManager.GetCheckedInPlayers() : new Transform[0];
            if (liftManager) liftManager.LaunchLifts(checkedIn);
        }
    }
}
