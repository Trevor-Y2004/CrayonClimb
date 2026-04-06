using UnityEngine;
using TMPro;

public class DeathManager : MonoBehaviour
{
    public TextMeshProUGUI deathText; // assign your existing TMP object in the scene
    private int deathCount = 0;

    void Start()
    {
        if (deathText == null)
        {
            Debug.LogError("Death Text is not assigned in the inspector!");
            return;
        }

        deathText.text = "Deaths: 0";
    }

    public void AddDeath()
    {
        if (deathText == null) return;

        deathCount++;
        deathText.text = "Deaths: " + deathCount;
    }
}