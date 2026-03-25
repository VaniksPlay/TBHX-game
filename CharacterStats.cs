using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Header("Base stats")]
    public float baseDamage = 10f;
    public float baseMoveSpeed = 5f;

    [HideInInspector] public float damage;
    [HideInInspector] public float moveSpeed;

    void Reset()
    {
        // editor convenience
        damage = baseDamage;
        moveSpeed = baseMoveSpeed;
    }

    void Awake()
    {
        // initialize current stats to base
        damage = baseDamage;
        moveSpeed = baseMoveSpeed;
    }
}