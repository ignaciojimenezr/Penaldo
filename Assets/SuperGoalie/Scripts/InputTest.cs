using UnityEngine;

public class InputTest : MonoBehaviour
{
    private void Update()
    {
        // Test all the keys
        if (Input.GetKeyDown(KeyCode.Alpha1)) Debug.Log("Key 1 pressed!");
        if (Input.GetKeyDown(KeyCode.Alpha2)) Debug.Log("Key 2 pressed!");
        if (Input.GetKeyDown(KeyCode.Alpha3)) Debug.Log("Key 3 pressed!");
        if (Input.GetKeyDown(KeyCode.Alpha4)) Debug.Log("Key 4 pressed!");
        if (Input.GetKeyDown(KeyCode.Q)) Debug.Log("Key Q pressed!");
        if (Input.GetKeyDown(KeyCode.W)) Debug.Log("Key W pressed!");
        if (Input.GetKeyDown(KeyCode.E)) Debug.Log("Key E pressed!");
        if (Input.GetKeyDown(KeyCode.R)) Debug.Log("Key R pressed!");
        if (Input.GetKeyDown(KeyCode.A)) Debug.Log("Key A pressed!");
        if (Input.GetKeyDown(KeyCode.S)) Debug.Log("Key S pressed!");
        if (Input.GetKeyDown(KeyCode.D)) Debug.Log("Key D pressed!");
        if (Input.GetKeyDown(KeyCode.F)) Debug.Log("Key F pressed!");
    }
}
