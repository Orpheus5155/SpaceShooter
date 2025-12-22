using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class GameOverController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI newHighScoreText;
    [SerializeField] private Button goToHighScoreButton;     // nút SAVE / CONTINUE

    private int finalScore;
    private bool isHighScore;

    void Start()
    {
        finalScore = PlayerPrefs.GetInt("FinalScore", 0);
        scoreText.text = finalScore.ToString("00000000");

        PlayerPrefs.SetInt("NewHighScoreCandidate", finalScore);
        PlayerPrefs.Save();

        newHighScoreText.gameObject.SetActive(false);
        goToHighScoreButton.gameObject.SetActive(false);

        isHighScore = HighScoreManager.IsHighScore(finalScore);

        if (isHighScore)
        {
            newHighScoreText.gameObject.SetActive(true);
            goToHighScoreButton.gameObject.SetActive(true);  // chỉ hiện khi là high score
            StartCoroutine(BlinkScoreText());
        }
    }

    // gọi từ Button
    public void OnGoToHighScoreButton()
    {
        SceneManager.LoadScene("HighScoreTable");
    }

    private System.Collections.IEnumerator BlinkScoreText()
    {
        Color[] colors = new Color[]
        {
            Color.yellow,
            new Color(1f, 0.5f, 0f),
            Color.red,
            Color.cyan,
            Color.magenta
        };

        int colorIndex = 0;
        float blinkSpeed = 3f;
        float colorChangeTime = 0.6f;

        Color baseColor = colors[colorIndex];
        float timer = 0f;

        while (true)
        {
            float a = Mathf.PingPong(Time.time * blinkSpeed, 1f);
            newHighScoreText.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);

            timer += Time.deltaTime;
            if (timer >= colorChangeTime)
            {
                timer = 0f;
                colorIndex = (colorIndex + 1) % colors.Length;
                baseColor = colors[colorIndex];
            }

            yield return null;
        }
    }
}
