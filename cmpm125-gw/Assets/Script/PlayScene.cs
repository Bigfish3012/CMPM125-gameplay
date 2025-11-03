using UnityEngine;
using TMPro;

public class PlayScene : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;

    void Start()
    {
        Debug.Log("PlayScene Start called");
        
        if (ScoreManager.Instance != null && scoreText != null)
        {
            ScoreManager.Instance.SetScoreText(scoreText);
            ScoreManager.Instance.ResetScore();
            Debug.Log("Score reset");
        }

        CountdownTimer timer = Object.FindFirstObjectByType<CountdownTimer>();
        if (timer != null)
        {
            if (timerText != null)
            {
                timer.SetTimerText(timerText);
                Debug.Log("Timer reset");
            }
            timer.ResetTimer();
            Debug.Log("Timer reset");
        }
        else
        {
            Debug.LogWarning("Timer not found in scene!");
        }

    }
}
