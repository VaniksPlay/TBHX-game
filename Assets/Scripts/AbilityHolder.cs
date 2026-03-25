using UnityEngine;

public class AbilityHolder : MonoBehaviour
{
    [SerializeField] private BaseAbility ability;
    [SerializeField] private Character character;
    public AbilityStates currentAbilityState = AbilityStates.Locked;

    public enum AbilityStates
    {
        Locked = 0,
        Casting = 1,
        Cooldown = 2,
        Ready = 3
    }

    private void Start()
    {
        character.trust.AddChangeListener(OnTrustChanged);
    }

    private void OnTrustChanged(int oldValue, int newValue)
    {
        if (newValue >= ability.trustRequirement)
        {
            currentAbilityState = AbilityStates.Ready;
        }
        else
        {
            currentAbilityState = AbilityStates.Locked;
        }
    }

    public void TriggerAbility()
    {
        if (currentAbilityState == AbilityStates.Locked)
        {
            Debug.Log("Ability Locked");   
        }
        else if (currentAbilityState == AbilityStates.Ready)
        {
            ability.Activate(this);
        }
    }

}
