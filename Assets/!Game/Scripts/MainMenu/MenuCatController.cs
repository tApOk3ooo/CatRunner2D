using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public sealed class MenuCatController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera _worldCamera;

    [Header("Visuals")]
    [SerializeField] private Sprite _sleepingSprite;
    [SerializeField] private Sprite _awakeSprite;

    [Header("Tips")]
    [SerializeField] private float _awakeDuration = 3.5f;
    [SerializeField] private string[] _tips =
    {
        "Мур... Води по котику быстрее, чтобы помочь ему быстрее!",
        "Голодному — рыбку, растрёпанному - расчёску, грязному — мыло.",
        "Не допускай двух ошибок подряд!"
    };

    private SpriteRenderer _spriteRenderer;
    private Collider2D _hitCollider;
    private Vector3 _baseScale;
    private float _awakeTimer;
    private int _tipIndex;
    private bool _isAwake;

    public event Action<string> TipTriggered;
    public event Action TipHidden;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _hitCollider = GetComponent<Collider2D>();
        _baseScale = transform.localScale;
        SetSleepingState();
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

    private void Update()
    {
        if (!_isAwake)
        {
            return;
        }

        transform.localScale = Vector3.Lerp(transform.localScale, _baseScale, Time.deltaTime * 10f);

        _awakeTimer -= Time.deltaTime;
        if (_awakeTimer <= 0f)
        {
            SetSleepingState();
        }
    }

    private void HandlePointerDown(Vector2 screenPosition)
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Vector3 worldPosition = GameRoot.Instance.InputReader.GetWorldPosition(_worldCamera);
        if (_hitCollider.OverlapPoint(worldPosition))
        {
            WakeUpAndSpeak();
        }
    }

    private void WakeUpAndSpeak()
    {
        _isAwake = true;
        _awakeTimer = _awakeDuration;
        _spriteRenderer.sprite = _awakeSprite;
        transform.localScale = new Vector3(_baseScale.x * 1.12f, _baseScale.y * 0.9f, _baseScale.z);

        string tip = _tips[_tipIndex];
        _tipIndex = (_tipIndex + 1) % _tips.Length;
        TipTriggered?.Invoke(tip);
    }

    private void SetSleepingState()
    {
        _isAwake = false;
        _spriteRenderer.sprite = _sleepingSprite;
        transform.localScale = _baseScale;
        TipHidden?.Invoke();
    }
}
