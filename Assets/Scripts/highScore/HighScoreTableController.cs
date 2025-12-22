using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScoreTableController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI newScoreText;

   [SerializeField] private TextMeshProUGUI[] posTexts   = new TextMeshProUGUI[5];
    [SerializeField] private TextMeshProUGUI[] scoreTexts = new TextMeshProUGUI[5];
    [SerializeField] private TextMeshProUGUI[] nameTexts  = new TextMeshProUGUI[5];
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private Button saveHighScoreButton;   // thêm tham chiếu Button

    void Start()
    {
        int candidateScore = PlayerPrefs.GetInt("NewHighScoreCandidate", 0);
        newScoreText.text = $"{candidateScore:00000000}";

        // nếu không có điểm mới thì disable input + nút
        bool hasNewScore = candidateScore > 0;
        playerNameInput.interactable   = hasNewScore;      // có thể set interactable cho TMP_InputField [web:28]
        saveHighScoreButton.interactable = hasNewScore;    // dùng thuộc tính interactable của Button [web:22]

        DisplayTop5HighScores();
    }

    private void DisplayTop5HighScores()
    {
        var top5Scores = HighScoreManager.GetTopHighScores(5);

        for (int i = 0; i < 5; i++)
        {
            posTexts[i].text = (i + 1).ToString();

            if (i < top5Scores.Count)
            {
                string color = i == 0 ? "#FFD700"
                            : i < 3 ? "#C0C0C0"
                                    : "#CD7F32";

                scoreTexts[i].text =
                    $"<color={color}>{top5Scores[i].score:00000000}</color>";

                nameTexts[i].text =
                    $"<color={color}>{top5Scores[i].name}</color>";
            }
            else
            {
                scoreTexts[i].text = "--------";
                nameTexts[i].text  = "-----";
            }
        }
    }

    public void OnSaveHighScoreButton()
    {
        // đề phòng: nếu bị bấm khi đang disable thì return
        if (!saveHighScoreButton.interactable) return;

        string playerName = playerNameInput.text;
        if (string.IsNullOrEmpty(playerName)) playerName = "PLAYER";

        int candidateScore = PlayerPrefs.GetInt("NewHighScoreCandidate", 0);
        if (HighScoreManager.IsHighScore(candidateScore, 5))
        {
            HighScoreManager.AddHighScore(candidateScore, playerName);
        }

        PlayerPrefs.DeleteKey("NewHighScoreCandidate");
        DisplayTop5HighScores();
    }
    
    public void OnBackToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
