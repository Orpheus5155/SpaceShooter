using UnityEngine;
using UnityEngine.UI;

public class LivesHUD : MonoBehaviour
{
    [SerializeField] private Text livesText;

    private bool _subscribed;

    private void Awake()
    {
        if (livesText == null)
        {
            livesText = GetComponent<Text>();
        }
    }

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void OnDisable()
    {
        if (_subscribed && LivesManager.Instance != null)
            LivesManager.Instance.LivesChanged -= OnLivesChanged;

        _subscribed = false;
    }

    private void Update()
    {
        if (!_subscribed)
            TrySubscribe();
    }

    private void TrySubscribe()
    {
        if (_subscribed)
            return;

        if (LivesManager.Instance == null)
            return;

        LivesManager.Instance.LivesChanged += OnLivesChanged;
        _subscribed = true;
        OnLivesChanged(LivesManager.Instance.Lives);
    }

    private void OnLivesChanged(int lives)
    {
        if (livesText != null)
        {
            livesText.text = lives.ToString("D2");
        }
    }
}
