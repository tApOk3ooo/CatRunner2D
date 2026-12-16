using UnityEngine;

public sealed class GameplayAudioBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioConfigSO _audioConfig;
    [SerializeField] private GameplayController _gameplayController;
    [SerializeField] private ToolTrayController _toolTrayController;

    [Header("Cooldowns")]
    [SerializeField] private float _rubSfxCooldown = 0.18f;
    [SerializeField] private float _wrongToolCooldown = 0.25f;
    [SerializeField] private float _timerTickThreshold = 3.5f;

    private CatController _boundCat;
    private float _nextRubSfxTime;
    private float _nextWrongToolSfxTime;
    private int _lastTickSecond = -1;

    private void OnEnable()
    {
        _gameplayController.GameOver += HandleGameOver;
        _toolTrayController.ToolGrabbed += HandleToolGrabbed;
        _toolTrayController.ToolReleased += HandleToolReleased;
    }

    private void Start()
    {
        GameRoot.Instance.AudioService.PlayMusic(_audioConfig.GameplayMusic);
    }

    private void Update()
    {
        CatController activeCat = FindFirstObjectByType<CatController>();
        if (activeCat != _boundCat)
        {
            BindCat(activeCat);
        }

        if (_boundCat == null || _boundCat.State != CatController.CatState.Active)
        {
            return;
        }

        if (_boundCat.RemainingTime <= _timerTickThreshold && _boundCat.RemainingTime > 0f)
        {
            int currentSecond = Mathf.CeilToInt(_boundCat.RemainingTime);
            if (currentSecond != _lastTickSecond)
            {
                _lastTickSecond = currentSecond;
                GameRoot.Instance.AudioService.PlaySfx(_audioConfig.TimerTickClip);
            }
        }
    }

    private void BindCat(CatController cat)
    {
        UnbindCat();
        _boundCat = cat;
        _lastTickSecond = -1;

        if (_boundCat == null)
        {
            return;
        }

        _boundCat.RubApplied += HandleRubApplied;
        _boundCat.WrongToolApplied += HandleWrongToolApplied;
        _boundCat.Solved += HandleCatSolved;
        _boundCat.Failed += HandleCatFailed;
    }

    private void UnbindCat()
    {
        if (_boundCat == null)
        {
            return;
        }

        _boundCat.RubApplied -= HandleRubApplied;
        _boundCat.WrongToolApplied -= HandleWrongToolApplied;
        _boundCat.Solved -= HandleCatSolved;
        _boundCat.Failed -= HandleCatFailed;
        _boundCat = null;
    }

    private void HandleRubApplied(CatProblemType problemType)
    {
        if (Time.unscaledTime < _nextRubSfxTime)
        {
            return;
        }

        _nextRubSfxTime = Time.unscaledTime + _rubSfxCooldown;

        AudioClip clip = problemType switch
        {
            CatProblemType.Hungry => _audioConfig.RubFeedClip,
            CatProblemType.Messy => _audioConfig.RubBrushClip,
            CatProblemType.Dirty => _audioConfig.RubWashClip,
            _ => null
        };

        GameRoot.Instance.AudioService.PlaySfx(clip);
    }

    private void HandleWrongToolApplied()
    {
        if (Time.unscaledTime < _nextWrongToolSfxTime)
        {
            return;
        }

        _nextWrongToolSfxTime = Time.unscaledTime + _wrongToolCooldown;
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.WrongToolClip);
    }

    private void HandleCatSolved(CatController cat)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.CatPurrClip);
    }

    private void HandleCatFailed(CatController cat)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.TimerExpiredClip);
    }

    private void HandleToolGrabbed(StickyToolItem tool)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.ToolGrabClip);
    }

    private void HandleToolReleased(StickyToolItem tool)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.ToolReleaseClip);
    }

    private void HandleGameOver(int finalScore, int highScore)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.GameOverClip);
    }

    private void OnDisable()
    {
        _gameplayController.GameOver -= HandleGameOver;
        _toolTrayController.ToolGrabbed -= HandleToolGrabbed;
        _toolTrayController.ToolReleased -= HandleToolReleased;
        UnbindCat();
    }
}
