using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MainMenuController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MenuCatController _menuCat;
    [SerializeField] private Transform _tableRoot;

    [Header("UI")]
    [SerializeField] private Button _playButton;
    [SerializeField] private TMP_Text _highScoreText;
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private GameObject _speechBubbleRoot;
    [SerializeField] private TMP_Text _speechBubbleText;

    [Header("Transition")]
    [SerializeField] private Vector3 _tableFlyOffset = new(0f, -10f, 0f);
    [SerializeField] private float _transitionDuration = 0.45f;
    [SerializeField] private float _bubbleVisibleDuration = 2.5f;

    private bool _isStartingGame;
    private int _bubbleVersion;

    private void OnEnable()
    {
        _menuCat.TipRequested += HandleTipRequested;
        _playButton.onClick.AddListener(HandlePlayClicked);

        _speechBubbleRoot.SetActive(false);
        _highScoreText.text = $"Best: {GameRoot.Instance.ProgressService.HighScore}";
        _coinsText.text = $"Coins: {GameRoot.Instance.WalletService.Coins}";
    }

    private void OnDisable()
    {
        _menuCat.TipRequested -= HandleTipRequested;
        _playButton.onClick.RemoveListener(HandlePlayClicked);
    }

    private void HandleTipRequested(string tipText)
    {
        _speechBubbleText.text = tipText;
        _speechBubbleRoot.SetActive(true);

        _bubbleVersion++;
        _ = HideBubbleAfterDelayAsync(_bubbleVersion, destroyCancellationToken);
    }

    private void HandlePlayClicked()
    {
        if (_isStartingGame)
        {
            return;
        }

        _isStartingGame = true;
        _playButton.interactable = false;
        _speechBubbleRoot.SetActive(false);

        _ = PlayAndLoadGameplayAsync(destroyCancellationToken);
    }

    private async Awaitable PlayAndLoadGameplayAsync(CancellationToken cancellationToken)
    {
        Vector3 startPosition = _tableRoot.position;
        Vector3 endPosition = startPosition + _tableFlyOffset;
        float elapsed = 0f;

        while (elapsed < _transitionDuration)
        {
            await Awaitable.NextFrameAsync(cancellationToken);
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / _transitionDuration));
            _tableRoot.position = Vector3.Lerp(startPosition, endPosition, normalizedTime);
        }

        _tableRoot.position = endPosition;
        await GameRoot.Instance.SceneLoader.LoadSceneAsync(SceneLoader.GameplayScene);
    }

    private async Awaitable HideBubbleAfterDelayAsync(int version, CancellationToken cancellationToken)
    {
        await Awaitable.WaitForSecondsAsync(_bubbleVisibleDuration, cancellationToken);
        if (cancellationToken.IsCancellationRequested || version != _bubbleVersion)
        {
            return;
        }

        _speechBubbleRoot.SetActive(false);
    }
}
