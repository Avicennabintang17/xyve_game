using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class FinishUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    public string nextSceneName;

    private bool isFinishActive = false;

    public void ShowFinish()
    {
        // Hitung score terlebih dahulu
        GameManager.instance.CalculateScore();

        panel.SetActive(true);
        isFinishActive = true;

        scoreText.text = "Score: " + GameManager.instance.score;
        highScoreText.text = "High Score: " + GameManager.instance.highScore;

        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!isFinishActive) return;

        // Tekan ENTER untuk lanjut ke scene berikutnya
        if (Input.GetKeyDown(KeyCode.Return))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}