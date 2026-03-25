using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private AbilityHolder _holder;


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _holder.TriggerAbility();
        }
    }
}
