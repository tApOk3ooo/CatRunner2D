using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform), typeof(Image), typeof(CanvasGroup))]
public sealed class StickyToolItem : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private ToolDataSO _data;

    [Header("Ощущение захвата")]
    [SerializeField] private float _grabbedScale = 1.15f;
    [SerializeField] private float _minRubWorldDistance = 0.01f;

    [Header("Пружинный возврат")]
    [SerializeField] private float _springStiffness = 280f;
    [SerializeField] private float _springDamping = 18f;
    [SerializeField] private float _stopThreshold = 0.5f;

    private RectTransform _rectTransform;
    private RectTransform _homeSlot;
    private RectTransform _dragLayer;
    private Image _iconImage;
    private CanvasGroup _canvasGroup;

    private Camera _worldCamera;
    private Camera _uiCamera;
    private CatController _activeCat;

    private bool _isDragging;
    private bool _isReturning;
    private bool _isUnlocked = true;
    private Vector2 _springVelocity;
    private Vector2 _previousWorldPosition;

    public CatProblemType ProblemType => _data.ProblemType;

    public event Action<StickyToolItem> Grabbed;
    public event Action<StickyToolItem> Released;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _iconImage = GetComponent<Image>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _homeSlot = (RectTransform)_rectTransform.parent;

        _iconImage.sprite = _data.Icon;
    }

    public void Initialize(Camera worldCamera, Camera uiCamera, RectTransform dragLayer)
    {
        _worldCamera = worldCamera;
        _uiCamera = uiCamera;
        _dragLayer = dragLayer;
    }

    public void SetActiveCat(CatController cat)
    {
        _activeCat = cat;
    }

    public void SetUnlocked(bool unlocked)
    {
        _isUnlocked = unlocked;
        _canvasGroup.alpha = unlocked ? 1f : 0.35f;
        _canvasGroup.blocksRaycasts = unlocked;

        if (!unlocked && _isDragging)
        {
            ReleaseToHome();
        }
    }

    public void OnPointerDown(PointerEventData pointerEventData)
    {
        if (!_isUnlocked)
        {
            return;
        }

        _isDragging = true;
        _isReturning = false;
        _springVelocity = Vector2.zero;

        _rectTransform.SetParent(_dragLayer, true);
        _rectTransform.localScale = Vector3.one * _grabbedScale;

        MoveToPointer(pointerEventData);
        _previousWorldPosition = ScreenToWorldPoint(pointerEventData.position);

        Grabbed?.Invoke(this);
    }

    public void OnDrag(PointerEventData pointerEventData)
    {
        if (!_isDragging)
        {
            return;
        }

        MoveToPointer(pointerEventData);

        Vector2 currentWorldPosition = ScreenToWorldPoint(pointerEventData.position);
        float worldDistance = Vector2.Distance(_previousWorldPosition, currentWorldPosition);
        _previousWorldPosition = currentWorldPosition;

        if (worldDistance < _minRubWorldDistance || _activeCat == null)
        {
            return;
        }

        if (_activeCat.ContainsWorldPoint(currentWorldPosition))
        {
            float progressDelta = worldDistance * _data.RubSensitivity;
            _activeCat.TryApplyRub(_data.ProblemType, progressDelta);
        }
    }

    public void OnPointerUp(PointerEventData pointerEventData)
    {
        if (!_isDragging)
        {
            return;
        }

        ReleaseToHome();
    }

    private void Update()
    {
        if (!_isReturning)
        {
            return;
        }

        Vector2 currentPosition = _rectTransform.anchoredPosition;
        Vector2 acceleration = (-currentPosition * _springStiffness) - (_springVelocity * _springDamping);

        _springVelocity += acceleration * Time.deltaTime;
        currentPosition += _springVelocity * Time.deltaTime;
        _rectTransform.anchoredPosition = currentPosition;

        float thresholdSquared = _stopThreshold * _stopThreshold;
        if (currentPosition.sqrMagnitude <= thresholdSquared && _springVelocity.sqrMagnitude <= thresholdSquared)
        {
            _rectTransform.anchoredPosition = Vector2.zero;
            _springVelocity = Vector2.zero;
            _isReturning = false;
        }
    }

    private void ReleaseToHome()
    {
        _isDragging = false;
        _isReturning = true;

        _rectTransform.SetParent(_homeSlot, true);
        _rectTransform.localScale = Vector3.one;

        Released?.Invoke(this);
    }

    private void MoveToPointer(PointerEventData pointerEventData)
    {
        RectTransform parentRect = (RectTransform)_rectTransform.parent;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, pointerEventData.position, _uiCamera, out Vector2 localPoint))
        {
            _rectTransform.anchoredPosition = localPoint;
        }
    }

    private Vector2 ScreenToWorldPoint(Vector2 screenPosition)
    {
        float zDistance = -_worldCamera.transform.position.z;
        Vector3 worldPoint = _worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, zDistance));
        return new Vector2(worldPoint.x, worldPoint.y);
    }
}
