using UnityEngine;

// This script runs automatically after the first scene loads and spawns the player hand with the OneHandedInput component.
public class AutoSetup : MonoBehaviour
{
    // This method is called once after a scene is loaded, without needing a GameObject in the scene.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        // Create a new GameObject named "Hand"
        GameObject hand = new GameObject("Hand");
        // Add Rigidbody2D (necessary for physics and the OneHandedInput script)
        Rigidbody2D rb = hand.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0; // No gravity for the hand
        // Add the one‑handed input script we already have
        hand.AddComponent<OneHandedInput>();
        // Position it at the centre of the scene
        hand.transform.position = Vector3.zero;
        Debug.Log("Hand GameObject created with OneHandedInput (auto‑setup).");
    }
}
