using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
// Reference: https://www.youtube.com/watch?v=POq1i8FyRyQ
public class CountdownTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private float initialTime = 5f;
    private float timeRemaining;

    private bool isOver = false;

    void Start()
    {
        timeRemaining = initialTime;
        isOver = false;
        Debug.Log("TimeRemaining = " + timeRemaining);
    }

    void Update()
    {
        if (isOver)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining < 0f)
        {
            timeRemaining = 0f;
        }

        if (timerText != null)
        {
            timerText.text = "Time: " + timeRemaining.ToString("0.0") + "s";
        }

        if (timeRemaining <= 0f)
        {
            isOver = true;
            Debug.Log("CountdownTimer: Game Over");
            SceneManager.LoadScene(2);
        }
    }

    public void ResetTimer()
    {
        timeRemaining = initialTime;
        isOver = false;
        Debug.Log("TimeRemaining = " + timeRemaining);
        if (timerText != null)
        {
            timerText.text = "Time: " + timeRemaining.ToString("0.0") + "s";
        }
    }

    public void SetTimerText(TextMeshProUGUI newTimerText)
    {
        timerText = newTimerText;
        if (timerText != null)
        {
            timerText.text = "Time: " + timeRemaining.ToString("0.0") + "s";
        }
    }

    public void AddTime(float amount)
    {
        timeRemaining += amount;
    }
}
