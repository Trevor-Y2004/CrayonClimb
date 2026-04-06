using UnityEngine;
using TMPro;

// Tracks player deaths and updates a UI TextMeshPro element
public class DeathManager : MonoBehaviour
{
    public TextMeshProUGUI deathText; // Assign your TMP object in the scene
    private int deathCount = 0;       // Internal counter for deaths

    void Start()
    {
        // --- Initialization ---
        // Ensure the TMP object is assigned to avoid runtime errors
        if (deathText == null)
        {
            Debug.LogError("Death Text is not assigned in the inspector!");
            return;
        }

        // Set initial text
        deathText.text = "Deaths: 0";
    }

    // --- Public API for other scripts ---
    // Call this method whenever the player dies
    public void AddDeath()
    {
        if (deathText == null) return;

        // Increment the death counter and update the UI
        deathCount++;
        deathText.text = "Deaths: " + deathCount;
    }
}