using UnityEngine;
using UnityEngine.SceneManagement;
// Reference: https://www.youtube.com/watch?v=MNUYe0PWNNs
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenuUI;
    private bool isPaused = false;

    void Start()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused)
            {
                Back();
            }
            else
            {
                Pause();
            }
        }
    }
    public void Home()
        {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void Back()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }   

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

}
