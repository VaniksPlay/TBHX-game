using System;
using UnityEngine;
using UnityEngine.Events;

public class TrustManager : MonoBehaviour
{
    public static TrustManager I;

    [Header("Trust (0..1000)")]
    [Range(0f, 1000f)]
    public float trust = 100f;            // legacy field (нижний регистр)

    // compatibility property (с заглавной буквы) — если чей-то код использует TrustManager.Trust
    public float Trust
    {
        get => trust;
        set => SetTrust(value);
    }

    // UnityEvent с двумя вариантами имён (на случай, если инспектор/скрипты назначали одно из них)
    public UnityEvent<float> OnTrustChanged = new UnityEvent<float>();
    public UnityEvent<float> onTrustChanged = new UnityEvent<float>();

    // plain C# event (для кода)
    public event Action<float> TrustChanged;

    void Awake()
    {
        if (I == null)
        {
            I = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // вызвать начальное состояние
        InvokeTrustEvents();
    }

    void InvokeTrustEvents()
    {
        OnTrustChanged?.Invoke(trust);
        onTrustChanged?.Invoke(trust);
        TrustChanged?.Invoke(trust);
    }

    public void AddTrust(float delta)
    {
        SetTrust(trust + delta);
    }

    public void SetTrust(float value)
    {
        float clamped = Mathf.Clamp(value, 0f, 1000f);
        if (Mathf.Approximately(clamped, trust)) return;
        trust = clamped;
        InvokeTrustEvents();
    }

    public float GetTrust() => trust;
}