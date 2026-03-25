using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Attach to trigger colliders in the world to start Tier2+ events.
    /// For now, it just tells WorldEventDirector which event to start.
    /// </summary>
    public class WorldEventTrigger : MonoBehaviour
    {
        public string eventId = "Crane";
        private WorldEventDirector director;

        private void Awake()
        {
            director = FindFirstObjectByType<WorldEventDirector>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (director) director.StartEvent(eventId);
            // Optional: disable trigger after start
            gameObject.SetActive(false);
        }
    }
}
