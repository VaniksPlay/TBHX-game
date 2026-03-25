using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TrustUI : MonoBehaviour
{
    [SerializeField] private Character character;
    [SerializeField] private TextMeshProUGUI trust;

    private void Start()
    {
        character.trust.AddChangeListener(OnTrustChanged);
        trust.text = character.trust.Value.ToString();
    }

    private void OnTrustChanged(int oldValue, int newValue)
    {
        trust.text = newValue.ToString();
    }

    private void OnDestroy()
    {
        character.trust.RemoveChangeListener(OnTrustChanged);
    }
}