using System.Collections;
using UnityEngine;

namespace HeroTrust.Tournament
{
    /// <summary>
    /// Anti-grav lift: smooth rise/fly with no VFX. You can add subtle audio.
    /// </summary>
    public class LiftPlatformController : MonoBehaviour
    {
        public float travelSeconds = 6f;
        public float hoverHeight = 0f; // handled by dock target

        private Transform player;

        public void AttachPlayer(Transform playerTransform)
        {
            player = playerTransform;
            // Optional: parent player to platform while moving
            player.SetParent(transform, true);
        }

        public void LaunchToDock(Transform dock)
        {
            Vector3 target = dock ? dock.position : transform.position + Vector3.up * 10f;
            StartCoroutine(MoveTo(target));
        }

        public void DropTo(Transform belowPoint)
        {
            Vector3 target = belowPoint ? belowPoint.position : transform.position + Vector3.down * 10f;
            StartCoroutine(MoveTo(target));
        }

        private IEnumerator MoveTo(Vector3 target)
        {
            Vector3 start = transform.position;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / Mathf.Max(0.01f, travelSeconds);
                transform.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, t));

                yield return null;
            }

            // Unparent player after travel if desired
            // player?.SetParent(null, true);
        }
    }
}
