using UnityEngine;

public class TrustTestInput : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Equals) || Input.GetKeyDown(KeyCode.KeypadPlus))
            TrustManager.I?.AddTrust(50f);  // +50

        if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
            TrustManager.I?.AddTrust(-50f); // -50

        if (Input.GetKeyDown(KeyCode.T))
            TrustManager.I?.SetTrust(800f); // jump to value

        if (Input.GetKeyDown(KeyCode.Y))
            TrustManager.I?.SetTrust(100f);
    }
}