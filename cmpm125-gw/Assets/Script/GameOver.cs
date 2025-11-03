using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI currentScoreText;
    [SerializeField] private TextMeshProUGUI HighScoreText;

    private void Start()
    {
        int lastScore = PlayerPrefs.GetInt("LastScore", 0);
        currentScoreText.text = "Score: " + lastScore.ToString();
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        HighScoreText.text = "High Score: " + highScore.ToString();
    }
    public void Back()
    {
        Debug.Log("GameOver.Back clicked. Return to PlayScene.");
        Time.timeScale = 1f;
        ScoreManager.Instance.ResetScore();
        SceneManager.LoadScene(1);
    }
    public void Home()
    {
        Debug.Log("GameOver.Home clicked. Return to MainMenu.");
        Time.timeScale = 1f;
        ScoreManager.Instance.ResetScore();
        SceneManager.LoadScene(0);
    }
}
