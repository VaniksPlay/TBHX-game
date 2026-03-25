using UnityEngine;

namespace HeroTrust.Tournament
{
    public class LiftSlotMarker : MonoBehaviour
    {
        public Transform CurrentPlayer { get; private set; }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            CurrentPlayer = other.transform;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (CurrentPlayer == other.transform) CurrentPlayer = null;
        }
    }
}
