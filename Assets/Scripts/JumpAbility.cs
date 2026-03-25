using UnityEngine;

[CreateAssetMenu(menuName = "Abilities/Jump", fileName = "Jump Ability")]
public class JumpAbility : BaseAbility
{
    public float jumpForce = 10f;
    
    public override void Activate(AbilityHolder holder)
    {
        Rigidbody rb = holder.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(Vector3.up * 10, ForceMode.Impulse);
        }
    }
}
