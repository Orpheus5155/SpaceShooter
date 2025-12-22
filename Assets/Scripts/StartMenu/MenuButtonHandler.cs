using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonHandler : MonoBehaviour
{
    // Nút START - Vào gameplay (SampleScene)
    public void PlayGame()
    {
        // Fade out nhạc menu trước khi vào game (1 giây)
        BackgroundMusicManager.FadeOutMusic(1f);
        
        SceneManager.LoadSceneAsync("SampleScene");
    }

    // Nút LEADERBOARD - Vào bảng điểm cao
    public void GoToLeaderboard()
    {
        SceneManager.LoadSceneAsync("HighScoreTable");
    }

    // Nút EXIT - Thoát game
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
