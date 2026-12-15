using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public sealed class CatController : MonoBehaviour
{
    public enum CatState
    {
        Entering,
        Active,
        LeavingHappy,
        LeavingAngry
    }

    [Header("Movement")]
    [SerializeField] private float _enterDuration = 0.35f;
    [SerializeField] private float _leaveDuration = 0.3f;
    [SerializeField] private float _verticalOffset = 8f;

    [Header("Problem Visual Cycle")]
    [SerializeField] private float _problemSpriteCycleInterval = 0.8f;

    private SpriteRenderer _spriteRenderer;
    private Collider2D _hitCollider;

    private readonly List<CatProblemSlot> _problems = new();
    private CatDataSO _data;
    private Vector3 _targetPosition;
    private float _maxTime;
    private float _remainingTime;
    private int _visualProblemIndex;
    private float _visualCycleTimer;

    public CatState State { get; private set; }
    public IReadOnlyList<CatProblemSlot> Problems => _problems;
    public float RemainingTime => _remainingTime;
    public float MaxTime => _maxTime;
    public float NormalizedTime => _maxTime > 0f ? Mathf.Clamp01(_remainingTime / _maxTime) : 0f;
    public int RewardCoins => _data.BaseRewardCoins;

    public event Action<CatController> Activated;
    public event Action ProblemsUpdated;
    public event Action<CatProblemType> RubApplied;
    public event Action<CatProblemType> ProblemResolved;
    public event Action WrongToolApplied;
    public event Action<CatController> Solved;
    public event Action<CatController> Failed;
    public event Action<CatController> Disappeared;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _hitCollider = GetComponent<Collider2D>();
    }

    public void Setup(CatDataSO data, IReadOnlyList<CatProblemType> problemTypes, float timeLimit, Vector3 centerPosition)
    {
        _data = data;
        _maxTime = Mathf.Max(1f, timeLimit);
        _remainingTime = _maxTime;
        _targetPosition = centerPosition;

        _problems.Clear();
        for (int index = 0; index < problemTypes.Count; index++)
        {
            _problems.Add(new CatProblemSlot(problemTypes[index]));
        }

        _visualProblemIndex = 0;
        _visualCycleTimer = 0f;
        ApplyCurrentProblemSprite();

        transform.position = _targetPosition + Vector3.up * _verticalOffset;
        ProblemsUpdated?.Invoke();

        _ = EnterRoutineAsync(destroyCancellationToken);
    }

    private void Update()
    {
        if (State != CatState.Active)
        {
            return;
        }

        _remainingTime -= Time.deltaTime;
        if (_remainingTime <= 0f)
        {
            _remainingTime = 0f;
            HandleTimeExpired();
            return;
        }

        UpdateProblemVisualCycle();
    }

    public bool ContainsWorldPoint(Vector2 worldPoint)
    {
        return State == CatState.Active && _hitCollider.OverlapPoint(worldPoint);
    }

    public bool TryApplyRub(CatProblemType toolType, float progressDelta)
    {
        if (State != CatState.Active)
        {
            return false;
        }

        CatProblemSlot matchingSlot = null;
        for (int index = 0; index < _problems.Count; index++)
        {
            if (_problems[index].Type == toolType && !_problems[index].IsResolved)
            {
                matchingSlot = _problems[index];
                break;
            }
        }

        if (matchingSlot == null)
        {
            WrongToolApplied?.Invoke();
            return false;
        }

        matchingSlot.AddProgress(progressDelta);
        RubApplied?.Invoke(toolType);
        ProblemsUpdated?.Invoke();

        if (matchingSlot.IsResolved)
        {
            ProblemResolved?.Invoke(matchingSlot.Type);
            CheckAllProblemsResolved();

            if (State == CatState.Active)
            {
                AdvanceToNextUnresolvedVisual();
            }
        }

        return true;
    }

    private void CheckAllProblemsResolved()
    {
        for (int index = 0; index < _problems.Count; index++)
        {
            if (!_problems[index].IsResolved)
            {
                return;
            }
        }

        State = CatState.LeavingHappy;
        _spriteRenderer.sprite = _data.HappySprite;

        Solved?.Invoke(this);
        _ = LeaveRoutineAsync(_targetPosition + Vector3.down * _verticalOffset, destroyCancellationToken);
    }

    private void HandleTimeExpired()
    {
        State = CatState.LeavingAngry;
        _spriteRenderer.sprite = _data.AngrySprite;

        Failed?.Invoke(this);
        _ = LeaveRoutineAsync(_targetPosition + Vector3.down * _verticalOffset, destroyCancellationToken);
    }

    private void UpdateProblemVisualCycle()
    {
        if (CountUnresolvedProblems() <= 1)
        {
            return;
        }

        _visualCycleTimer += Time.deltaTime;
        if (_visualCycleTimer >= _problemSpriteCycleInterval)
        {
            _visualCycleTimer = 0f;
            AdvanceToNextUnresolvedVisual();
        }
    }

    private void AdvanceToNextUnresolvedVisual()
    {
        for (int offset = 1; offset <= _problems.Count; offset++)
        {
            int candidateIndex = (_visualProblemIndex + offset) % _problems.Count;
            if (!_problems[candidateIndex].IsResolved)
            {
                _visualProblemIndex = candidateIndex;
                _visualCycleTimer = 0f;
                ApplyCurrentProblemSprite();
                return;
            }
        }
    }

    private void ApplyCurrentProblemSprite()
    {
        CatProblemSlot currentSlot = _problems[_visualProblemIndex];
        _spriteRenderer.sprite = _data.GetProblemSprite(currentSlot.Type);
    }

    private int CountUnresolvedProblems()
    {
        int count = 0;
        for (int index = 0; index < _problems.Count; index++)
        {
            if (!_problems[index].IsResolved)
            {
                count++;
            }
        }

        return count;
    }

    private async Awaitable EnterRoutineAsync(CancellationToken cancellationToken)
    {
        State = CatState.Entering;
        await MoveAsync(transform.position, _targetPosition, _enterDuration, cancellationToken);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        State = CatState.Active;
        Activated?.Invoke(this);
    }

    private async Awaitable LeaveRoutineAsync(Vector3 endPosition, CancellationToken cancellationToken)
    {
        await MoveAsync(transform.position, endPosition, _leaveDuration, cancellationToken);

        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        Disappeared?.Invoke(this);
    }

    private async Awaitable MoveAsync(Vector3 startPosition, Vector3 endPosition, float duration, CancellationToken cancellationToken)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            await Awaitable.NextFrameAsync(cancellationToken);
            elapsed += Time.deltaTime;
            float normalizedTime = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            transform.position = Vector3.Lerp(startPosition, endPosition, normalizedTime);
        }

        transform.position = endPosition;
    }
}
