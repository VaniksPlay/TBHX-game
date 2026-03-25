using System.Collections;
using UnityEngine;

namespace HeroTrust.Systems
{
    /// <summary>
    /// Controls HUD visibility so it doesn't distract players.
    /// - Out of combat: faded
    /// - In combat: full
    /// - Highlight: temporary full alpha
    /// </summary>
    public class HudVisibilityController : MonoBehaviour
    {
        [Header("Refs")]
        public CanvasGroup hudGroup;
        public HeroTrust.Core.PlayerCombatState combatState; // optional; can be null

        [Header("Alpha")]
        [Range(0f, 1f)] public float outOfCombatAlpha = 0.35f;
        [Range(0f, 1f)] public float inCombatAlpha = 1.0f;

        [Header("Smoothing")]
        public float lerpSpeed = 8f;

        private float targetAlpha;
        private Coroutine highlightRoutine;

        private void Awake()
        {
            if (!hudGroup) hudGroup = GetComponent<CanvasGroup>();
            if (!combatState) combatState = FindFirstObjectByType<HeroTrust.Core.PlayerCombatState>();

            targetAlpha = outOfCombatAlpha;
            if (hudGroup) hudGroup.alpha = targetAlpha;
        }

        private void Update()
        {
            // If we have combatState, drive alpha automatically.
            if (combatState != null)
                targetAlpha = combatState.InCombat ? inCombatAlpha : outOfCombatAlpha;

            // Smooth alpha
            if (hudGroup)
                hudGroup.alpha = Mathf.Lerp(hudGroup.alpha, targetAlpha, Time.deltaTime * lerpSpeed);

            // OPTIONAL TEST HOTKEYS (you can remove later):
            // F1 = toggle combat state if combatState exists
            if (combatState != null && Input.GetKeyDown(KeyCode.F1))
                combatState.SetInCombat(!combatState.InCombat);

            // F2 = highlight HUD for 2 seconds
            if (Input.GetKeyDown(KeyCode.F2))
                Highlight(2f);
        }

        public void SetCombat(bool inCombat)
        {
            if (combatState != null) combatState.SetInCombat(inCombat);
            targetAlpha = inCombat ? inCombatAlpha : outOfCombatAlpha;
        }

        public void Highlight(float seconds = 2f)
        {
            if (highlightRoutine != null) StopCoroutine(highlightRoutine);
            highlightRoutine = StartCoroutine(HighlightRoutine(seconds));
        }

        private IEnumerator HighlightRoutine(float seconds)
        {
            float prevTarget = targetAlpha;
            if (combatState != null && !combatState.InCombat)
            yield break; // вне боя не подсвечиваем HUD

            targetAlpha = inCombatAlpha;
            yield return new WaitForSeconds(seconds);

            // restore based on combat state or previous target
            if (combatState != null)
                targetAlpha = combatState.InCombat ? inCombatAlpha : outOfCombatAlpha;
            else
                targetAlpha = prevTarget;

            highlightRoutine = null;
        }
    }
}