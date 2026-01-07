using UnityEngine;

public class BasketballHoop : MonoBehaviour
{
    [Header("Scoring")]
    public int pointValue = 2;
    public ParticleSystem scoreEffect;
    public AudioClip scoreSound;
    
    private AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
    }
    
    void OnTriggerEnter(Collider other)
    {
        // Check if basketball entered the hoop trigger
        if (other.CompareTag("Basketball"))
        {
            // Find player and add score
            PlayerController player = GameObject.FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.AddScore(pointValue);
                
                // Trigger victory animation
                player.GetComponent<Animator>().SetTrigger("Victory");
            }
            
            // Visual feedback
            if (scoreEffect != null)
                scoreEffect.Play();
            
            // Audio feedback
            if (audioSource != null && scoreSound != null)
                audioSource.PlayOneShot(scoreSound);
            
            // Destroy ball after scoring
            Destroy(other.gameObject, 0.5f);
        }
    }
}