using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Key")]
    public bool hasKey = false;

    [Header("Score")]
    public int score = 0;
    public int highScore = 0;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Player")]
    public PlayerMovement playerHealth;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            highScore = PlayerPrefs.GetInt("HighScore", 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (highScoreText != null)
            highScoreText.text = "High Score: " + highScore;
    }

    public void CalculateScore()
    {
        score = 0;

        // Bonus mengambil kunci
        if (hasKey)
            score += 500;

        // Bonus HP tersisa
        if (playerHealth != null)
            score += Mathf.RoundToInt(playerHealth.currentHealth * 100);

        // Simpan High Score
        if (score > highScore)
        {
            highScore = score;

            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }

        Debug.Log("=== SCORE CALCULATED ===");
        Debug.Log("Has Key: " + hasKey);
        Debug.Log("Current HP: " + (playerHealth != null ? playerHealth.currentHealth : 0));
        Debug.Log("Final Score: " + score);
        Debug.Log("High Score: " + highScore);
    }
}