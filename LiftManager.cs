using UnityEngine;

namespace HeroTrust.Tournament
{
    /// <summary>
    /// Spawns/controls individual anti-grav lifts that rise without VFX.
    /// Each checked-in player gets their own lift.
    /// </summary>
    public class LiftManager : MonoBehaviour
    {
        public LiftPlatformController liftPrefab;
        public Transform[] dockPoints; // points on arena edge (5 for LHS, 2 for duel)

        public void LaunchLifts(Transform[] players)
        {
            if (!liftPrefab) { Debug.LogWarning("Lift prefab missing."); return; }
            for (int i = 0; i < players.Length; i++)
            {
                var lift = Instantiate(liftPrefab, players[i].position, Quaternion.identity);
                lift.AttachPlayer(players[i]);
                Transform dock = (dockPoints != null && i < dockPoints.Length) ? dockPoints[i] : null;
                lift.LaunchToDock(dock);
            }
        }
    }
}
