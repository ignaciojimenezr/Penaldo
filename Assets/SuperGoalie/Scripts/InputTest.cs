using UnityEngine;

public class InputTest : MonoBehaviour
{
    private void Update()
    {
        // Log only the keys used in the game
        if (Input.GetKeyDown(KeyCode.Q)) Debug.Log("Q");
        if (Input.GetKeyDown(KeyCode.R)) Debug.Log("R");
        if (Input.GetKeyDown(KeyCode.A)) Debug.Log("A");
        if (Input.GetKeyDown(KeyCode.F)) Debug.Log("F");
    }
}
