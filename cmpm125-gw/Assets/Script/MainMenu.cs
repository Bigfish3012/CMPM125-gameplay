using UnityEngine;
using UnityEngine.SceneManagement;
// Reference: https://www.youtube.com/watch?v=DX7HyN7oJjE
public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        Debug.Log("MainMenu.PlayGame clicked. Change to PlayScene");
        SceneManager.LoadScene(1);
    }
}
