using UnityEngine;
using TMPro;

public class LevelEndTrigger : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI winText; // assign TMP object (disabled by default)

    [Header("Audio")]
    public AudioSource sfxAudioSource; // assign in inspector
    public AudioClip winSFX;

    [Header("Settings")]
    public bool freezeTime = true;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;
        //once player hits flag congratulate them

        triggered = true;

        // Show TMP message
        if (winText != null)
            winText.gameObject.SetActive(true);

        // Play sound
        if (sfxAudioSource != null && winSFX != null)
            sfxAudioSource.PlayOneShot(winSFX);

        // Optionally freeze the game
        if (freezeTime)
            Time.timeScale = 0f;
    }
}