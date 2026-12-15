using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public sealed class BackgroundPresenter : MonoBehaviour
{
    [SerializeField] private ShopPanelView _shopPanel;
    [SerializeField] private List<ShopItemDataSO> _backgroundItems = new();

    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (_shopPanel != null)
        {
            _shopPanel.BackgroundSelectionChanged += ApplySelectedBackground;
        }
    }

    private void OnDisable()
    {
        if (_shopPanel != null)
        {
            _shopPanel.BackgroundSelectionChanged -= ApplySelectedBackground;
        }
    }

    private void Start()
    {
        ApplySelectedBackground();
    }

    public void ApplySelectedBackground()
    {
        string selectedId = GameRoot.Instance.ProgressService.SelectedBackgroundId;
        for (int index = 0; index < _backgroundItems.Count; index++)
        {
            if (_backgroundItems[index].Id == selectedId)
            {
                _spriteRenderer.sprite = _backgroundItems[index].BackgroundSprite;
                return;
            }
        }
    }
}
