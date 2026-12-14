using System;
using System.Threading;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public sealed class MenuCatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera _worldCamera;
    [SerializeField] private MenuCatTipsSO _tipsConfig;

    [Header("Visuals")]
    [SerializeField] private Sprite _sleepingSprite;
    [SerializeField] private Sprite _awakeSprite;
    [SerializeField] private float _awakeDuration = 2f;
    [SerializeField] private float _pokeScale = 1.12f;

    private SpriteRenderer _spriteRenderer;
    private Collider2D _hitCollider;
    private Vector3 _baseScale;
    private int _tipIndex;
    private int _reactionVersion;

    public event Action<string> TipRequested;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _hitCollider = GetComponent<Collider2D>();
        _baseScale = transform.localScale;
        _spriteRenderer.sprite = _sleepingSprite;
    }

    private void OnEnable()
    {
        GameRoot.Instance.InputReader.OnPointerDown += HandlePointerDown;
    }

    private void OnDisable()
    {
        if (GameRoot.Instance != null)
        {
            GameRoot.Instance.InputReader.OnPointerDown -= HandlePointerDown;
        }
    }

    private void HandlePointerDown(Vector2 screenPosition)
    {
        Vector3 worldPosition = GameRoot.Instance.InputReader.GetWorldPosition(_worldCamera);
        if (!_hitCollider.OverlapPoint(worldPosition))
        {
            return;
        }

        string tip = _tipsConfig.GetNextTip(ref _tipIndex);
        TipRequested?.Invoke(tip);

        _reactionVersion++;
        _ = PlayPokeReactionAsync(_reactionVersion, destroyCancellationToken);
    }

    private async Awaitable PlayPokeReactionAsync(int version, CancellationToken cancellationToken)
    {
        _spriteRenderer.sprite = _awakeSprite;
        transform.localScale = _baseScale * _pokeScale;

        await Awaitable.WaitForSecondsAsync(0.12f, cancellationToken);
        if (cancellationToken.IsCancellationRequested || version != _reactionVersion)
        {
            return;
        }

        transform.localScale = _baseScale;

        await Awaitable.WaitForSecondsAsync(_awakeDuration, cancellationToken);
        if (cancellationToken.IsCancellationRequested || version != _reactionVersion)
        {
            return;
        }

        _spriteRenderer.sprite = _sleepingSprite;
    }
}
