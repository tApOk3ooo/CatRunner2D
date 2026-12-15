using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _highScoreText;
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private Button _playButton;

    [Header("Transition Animation")]
    [SerializeField] private Transform _tableRoot;
    [SerializeField] private float _flyAwayDuration = 0.45f;
    [SerializeField] private Vector3 _flyAwayOffset = new(0f, -10f, 0f);

    private bool _isTransitioning;

    private void OnEnable()
    {
        _playButton.onClick.AddListener(HandlePlayClicked);
        RefreshStats();
    }

    private void OnDisable()
    {
        _playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void RefreshStats()
    {
        _highScoreText.text = $"Рекорд: {GameRoot.Instance.ProgressService.HighScore}";
        _coinsText.text = $"Монеты: {GameRoot.Instance.WalletService.Coins}";
    }

    private void HandlePlayClicked()
    {
        if (_isTransitioning)
        {
            return;
        }

        _ = StartGameTransitionAsync(destroyCancellationToken);
    }

    private async Awaitable StartGameTransitionAsync(CancellationToken cancellationToken)
    {
        _isTransitioning = true;
        _playButton.interactable = false;

        Vector3 startPosition = _tableRoot.position;
        Vector3 endPosition = startPosition + _flyAwayOffset;
        float elapsed = 0f;

        while (elapsed < _flyAwayDuration)
        {
            await Awaitable.NextFrameAsync(cancellationToken);
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / _flyAwayDuration));
            _tableRoot.position = Vector3.Lerp(startPosition, endPosition, normalizedTime);
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        await GameRoot.Instance.SceneLoader.LoadSceneAsync(SceneLoader.GameplayScene);
    }
}
