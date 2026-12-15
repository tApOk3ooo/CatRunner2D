using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShopItemCardView : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _buttonText;
    [SerializeField] private Button _actionButton;

    private ShopItemDataSO _itemData;
    private Action<ShopItemDataSO> _clickedCallback;

    public void Bind(ShopItemDataSO itemData, bool isUnlocked, bool isSelected, bool canAfford, Action<ShopItemDataSO> onClicked)
    {
        _itemData = itemData;
        _clickedCallback = onClicked;

        _iconImage.sprite = itemData.Icon;
        _titleText.text = itemData.DisplayName;

        if (isSelected)
        {
            _buttonText.text = "Selected";
            _actionButton.interactable = false;
        }
        else if (isUnlocked)
        {
            _buttonText.text = "Select";
            _actionButton.interactable = true;
        }
        else
        {
            _buttonText.text = $"{itemData.Price}";
            _actionButton.interactable = canAfford;
        }

        _actionButton.onClick.RemoveListener(HandleClick);
        _actionButton.onClick.AddListener(HandleClick);
    }

    private void HandleClick()
    {
        _clickedCallback?.Invoke(_itemData);
    }

    private void OnDestroy()
    {
        _actionButton.onClick.RemoveListener(HandleClick);
    }
}
