using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Simplified fan demand controller.
    /// In this skeleton, it only starts a Surge Window for big events (Tier2+).
    /// </summary>
    public class FanDemandManager : MonoBehaviour
    {
        public enum DemandType { Savior, Showman, Avenger, Unbreakable }

        [SerializeField] private DemandType currentDemand = DemandType.Savior;
        public DemandType CurrentDemand => currentDemand;

        public void SetDemand(DemandType type)
        {
            currentDemand = type;
        }
    }
}
