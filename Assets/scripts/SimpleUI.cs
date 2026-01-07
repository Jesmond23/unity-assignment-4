using UnityEngine;
using TMPro;

public class SimpleUI : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI instructionsText;
    private PlayerController player;
    
    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        
        if (instructionsText != null)
        {
            instructionsText.text = "WSAD: Move\nLeft Click: Shoot\nC: Celebrate\nSpace: Jump";
        }
    }
    
    void Update()
    {
        if (player != null && scoreText != null)
        {
            scoreText.text = "Score: " + player.score;
        }
    }
}
