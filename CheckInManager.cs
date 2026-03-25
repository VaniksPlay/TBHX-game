using System.Collections.Generic;
using UnityEngine;

namespace HeroTrust.Tournament
{
    /// <summary>
    /// Players check-in by standing on their lift slot at timer 0.
    /// This is a skeleton: it records any collider tagged Player inside slots.
    /// </summary>
    public class CheckInManager : MonoBehaviour
    {
        [SerializeField] private List<LiftSlotMarker> slots = new();

        public Transform[] GetCheckedInPlayers()
        {
            var list = new List<Transform>();
            foreach (var slot in slots)
            {
                if (!slot) continue;
                var p = slot.CurrentPlayer;
                if (p) list.Add(p);
            }
            return list.ToArray();
        }
    }
}
