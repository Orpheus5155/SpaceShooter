using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{

    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Intro");
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadSceneAsync("MenuScene");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void LeaderBoard()
    {
        SceneManager.LoadSceneAsync("HighScoreTable");
    }

}
