using UnityEngine;

[CreateAssetMenu(fileName = "BaseAbility", menuName = "Scriptable Objects/BaseAbility")]
public abstract class BaseAbility : ScriptableObject
{
    [Header("Cooldown Settings")]
    public float cooldown = 1f;
    public float trustRequirement = 55f;

    public abstract void Activate(AbilityHolder holder);

}
