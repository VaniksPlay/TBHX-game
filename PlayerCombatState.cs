using UnityEngine;

namespace HeroTrust.Core
{
    public class PlayerCombatState : MonoBehaviour
    {
        public bool InCombat { get; private set; }

        public void SetInCombat(bool value) => InCombat = value;
    }
}
