using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class GameplayHudView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameplayController _gameplayController;

    [Header("Top HUD")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private TMP_Text _mistakesText;

    [Header("Game Over Panel")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _highScoreText;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _menuButton;

    private void OnEnable()
    {
        _gameplayController.ScoreChanged += HandleScoreChanged;
        _gameplayController.MistakesChanged += HandleMistakesChanged;
        _gameplayController.GameOver += HandleGameOver;
        GameRoot.Instance.WalletService.CoinsChanged += HandleCoinsChanged;

        _restartButton.onClick.AddListener(HandleRestartClicked);
        _menuButton.onClick.AddListener(HandleMenuClicked);

        _gameOverPanel.SetActive(false);
        HandleCoinsChanged(GameRoot.Instance.WalletService.Coins);
    }

    private void OnDisable()
    {
        _gameplayController.ScoreChanged -= HandleScoreChanged;
        _gameplayController.MistakesChanged -= HandleMistakesChanged;
        _gameplayController.GameOver -= HandleGameOver;

        if (GameRoot.Instance != null)
        {
            GameRoot.Instance.WalletService.CoinsChanged -= HandleCoinsChanged;
        }

        _restartButton.onClick.RemoveListener(HandleRestartClicked);
        _menuButton.onClick.RemoveListener(HandleMenuClicked);
    }

    private void HandleScoreChanged(int score)
    {
        _scoreText.text = $"Score: {score}";
    }

    private void HandleCoinsChanged(int coins)
    {
        _coinsText.text = $"Coins: {coins}";
    }

    private void HandleMistakesChanged(int mistakes, int maxMistakes)
    {
        _mistakesText.text = $"Mistakes: {mistakes} / {maxMistakes}";
    }

    private void HandleGameOver(int finalScore, int highScore)
    {
        _finalScoreText.text = $"Score: {finalScore}";
        _highScoreText.text = $"Best: {highScore}";
        _gameOverPanel.SetActive(true);
    }

    private void HandleRestartClicked()
    {
        _ = GameRoot.Instance.SceneLoader.LoadSceneAsync(SceneLoader.GameplayScene);
    }

    private void HandleMenuClicked()
    {
        _ = GameRoot.Instance.SceneLoader.LoadSceneAsync(SceneLoader.MainMenuScene);
    }
}
