using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(CharacterStats))]
public class PowerScaler : MonoBehaviour
{
    public float trustToDamageFactor = 0.002f;
    public float trustToSpeedFactor = 0.0005f;

    CharacterStats stats;

    // Совместимость: публичное поле/свойство
    [Header("Runtime values")]
    [SerializeField] float powerPercent = 0f;    // 0..100 (можно использовать как процент "силы")
    public float PowerPercent
    {
        get => powerPercent;
        private set
        {
            if (Mathf.Approximately(powerPercent, value)) return;
            powerPercent = value;
            OnPowerPercentChanged?.Invoke(powerPercent);
            PowerPercentChanged?.Invoke(powerPercent);
        }
    }

    public UnityEvent<float> OnPowerPercentChanged = new UnityEvent<float>();
    public event Action<float> PowerPercentChanged;

    void Awake()
    {
        stats = GetComponent<CharacterStats>();
        // init
        ApplyTrust( (TrustManager.I != null) ? TrustManager.I.GetTrust() : 0f );
    }

    void OnEnable()
    {
        if (TrustManager.I != null) TrustManager.I.TrustChanged += OnTrustChanged;
    }

    void OnDisable()
    {
        if (TrustManager.I != null) TrustManager.I.TrustChanged -= OnTrustChanged;
    }

    void OnTrustChanged(float t) => ApplyTrust(t);

    void ApplyTrust(float t)
    {
        // линейная зависимость (можно заменить на AnimationCurve)
        stats.damage = stats.baseDamage * (1f + t * trustToDamageFactor);
        stats.moveSpeed = stats.baseMoveSpeed * (1f + t * trustToSpeedFactor);

        // пример вычисляемого "процента силы" 0..100
        PowerPercent = Mathf.Clamp01(t / 1000f) * 100f;
    }
}