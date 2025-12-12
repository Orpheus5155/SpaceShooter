using UnityEngine;
using UnityEngine.UI;

public class GameOverScore : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text finalScoreText; // Unity UI Text
    [SerializeField] private string prefix = "Final Score: ";

    private void Start()
    {
        int finalScore = PlayerPrefs.GetInt("FinalScore", 0);

        // Prefer assigned reference
        if (finalScoreText != null)
        {
            finalScoreText.text = prefix + finalScore.ToString("D8");
            return;
        }

        // Fallback: try to find by name for convenience
        var uiText = GameObject.Find("FinalScoreText")?.GetComponent<Text>();
        if (uiText != null)
        {
            uiText.text = prefix + finalScore.ToString("D8");
        }
    }
}
