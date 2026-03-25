using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class WristHoloUI : MonoBehaviour
{
    [Header("UI refs")]
    public Image trustBarFill;            // Image type = Filled (Fill Amount)
    public TextMeshProUGUI trustText;     // TMP text showing numeric trust
    public Image surgeIcon;               // optional icon that flashes during surge

    [Header("Visuals")]
    public Color lowColor = Color.red;
    public Color highColor = new Color(0.2f, 0.9f, 1f); // cyan holo
    [Range(0f,1000f)] public float surgeThreshold = 600f;

    Coroutine surgeCoroutine;

    void Start()
    {
        if (TrustManager.I != null)
            TrustManager.I.onTrustChanged.AddListener(UpdateUI);

        // initial update
        if (TrustManager.I != null)
            UpdateUI(TrustManager.I.GetTrust());
    }

    void OnDestroy()
    {
        if (TrustManager.I != null)
            TrustManager.I.onTrustChanged.RemoveListener(UpdateUI);
    }

    void UpdateUI(float trust)
    {
        float tNorm = Mathf.Clamp01(trust / 1000f); // normalized 0..1

        // fill
        if (trustBarFill) trustBarFill.fillAmount = tNorm;

        // color lerp
        if (trustBarFill) trustBarFill.color = Color.Lerp(lowColor, highColor, tNorm);

        // text
        if (trustText) trustText.text = $"{Mathf.RoundToInt(trust)} / 1000";

        // surge icon blinking
        if (surgeIcon)
        {
            if (trust >= surgeThreshold)
            {
                if (surgeCoroutine == null) surgeCoroutine = StartCoroutine(SurgePulse());
            }
            else
            {
                if (surgeCoroutine != null) { StopCoroutine(surgeCoroutine); surgeCoroutine = null; surgeIcon.color = Color.white; }
            }
        }
    }

    IEnumerator SurgePulse()
    {
        while (true)
        {
            // pulse between base and bright
            float t = 0f;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime * 2f;
                surgeIcon.color = Color.Lerp(Color.white, highColor, Mathf.PingPong(t,1f));
                yield return null;
            }
            yield return null;
        }
    }
}