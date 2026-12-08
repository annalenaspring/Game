using UnityEngine;

/// <summary>
/// Basisklasse für alle Bounty-Typen.
/// Erbt von dieser Klasse für Score-, Ability- und Final-Bounties.
///
/// SETUP für ein Bounty-Prefab:
///   1. Sphere GameObject erstellen
///   2. SphereCollider → Is Trigger = true
///   3. Tag = "Bounty"
///   4. Dieses Script (oder eine Subklasse) drauf
///   5. Als Prefab in Assets/_Game/Prefabs/Bounties/ speichern
///   6. Material: leuchtendes/emissives Material zuweisen
/// </summary>
public class BountyBase : MonoBehaviour
{
    [Header("Bounty Einstellungen")]
    [Tooltip("Punkte die dieser Bounty gibt")]
    public int scoreValue = 100;

    [Tooltip("Gehört zum Spielfortschritt (sequenziell)")]
    public bool isProgressBounty = true;

    [Tooltip("Letzter Progress Bounty → schliesst das Level ab")]
    public bool isFinalBounty = false;

    [Header("Audio")]
    public AudioClip collectSound;
    [Range(0f, 1f)] public float collectVolume = 1f;

    // Damit der Bounty nicht mehrfach eingesammelt wird
    private bool collected = false;

    /// <summary>
    /// Wird aufgerufen wenn die Schlange diesen Bounty berührt.
    /// Kann in Subklassen überschrieben werden für Spezialeffekte.
    /// </summary>
    public virtual void Collect()
    {
        if (collected) return;
        collected = true;

        // Sound abspielen (vor Destroy, da Objekt gleich weg ist)
        if (collectSound != null)
        {
            // 2D-Sound: immer gleich laut, kein räumlicher Effekt
            GameObject tempAudio = new GameObject("BountySound");
            AudioSource src = tempAudio.AddComponent<AudioSource>();
            src.clip = collectSound;
            src.spatialBlend = 0f; // 0 = 2D
            src.volume = collectVolume;
            src.Play();
            Destroy(tempAudio, collectSound.length + 0.1f);
        }

        // Kamera-Shake + Vibration
        FindAnyObjectByType<OrbitCamera>()?.Shake();
#if UNITY_IOS || UNITY_ANDROID
        Handheld.Vibrate();
#endif

        // Score hinzufügen
        ScoreManager.Instance?.AddScore(scoreValue);

        // BountySpawner informieren → nächsten Bounty spawnen
        BountySpawner.Instance?.OnBountyCollected(this);

        // Level abschliessen wenn Final-Bounty (versetzt zum Collect-Sound)
        if (isFinalBounty)
            LevelManager.Instance?.WinDelayed(winDelay);

        Destroy(gameObject);
    }

    [Header("Win Verzögerung")]
    [Tooltip("Sekunden nach dem Collect-Sound bis der Win-Sound kommt")]
    public float winDelay = 0.8f;

    // Optionale Animations-/Rotationslogik
    void Update()
    {
        // Bounty dreht sich langsam (visuelles Feedback)
        transform.Rotate(Vector3.up, 90f * Time.deltaTime);
    }
}
