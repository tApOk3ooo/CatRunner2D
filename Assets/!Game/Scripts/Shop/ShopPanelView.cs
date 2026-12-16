using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShopPanelView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _cardsContainer;
    [SerializeField] private ShopItemCardView _cardPrefab;
    [SerializeField] private TMP_Text _coinsText;
    [SerializeField] private Button _closeButton;

    [Header("Catalog")]
    [SerializeField] private List<ShopItemDataSO> _catalog = new();

    private readonly List<ShopItemCardView> _spawnedCards = new();

    public event Action BackgroundSelectionChanged;
    public event Action Opened;
    public event Action Closed;
    public event Action ItemPurchased;
    public event Action ItemSelected;

    private void OnEnable()
    {
        _closeButton.onClick.AddListener(Close);
        GameRoot.Instance.WalletService.CoinsChanged += HandleCoinsChanged;
        Refresh();
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(Close);
        if (GameRoot.Instance != null)
        {
            GameRoot.Instance.WalletService.CoinsChanged -= HandleCoinsChanged;
        }
    }

    public void Open()
    {
        gameObject.SetActive(true);
        Opened?.Invoke();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    private void HandleCoinsChanged(int coins)
    {
        Refresh();
    }

    private void Refresh()
    {
        WalletService wallet = GameRoot.Instance.WalletService;
        ProgressService progress = GameRoot.Instance.ProgressService;

        _coinsText.text = $"Coins: {wallet.Coins}";
        EnsureCardPool(_catalog.Count);

        for (int index = 0; index < _catalog.Count; index++)
        {
            ShopItemDataSO item = _catalog[index];
            bool isUnlocked = IsItemUnlocked(item, progress);
            bool isSelected = IsItemSelected(item, progress);
            bool canAfford = wallet.Coins >= item.Price;

            _spawnedCards[index].gameObject.SetActive(true);
            _spawnedCards[index].Bind(item, isUnlocked, isSelected, canAfford, HandleItemAction);
        }

        for (int index = _catalog.Count; index < _spawnedCards.Count; index++)
        {
            _spawnedCards[index].gameObject.SetActive(false);
        }
    }

    private void EnsureCardPool(int requiredCount)
    {
        while (_spawnedCards.Count < requiredCount)
        {
            ShopItemCardView card = Instantiate(_cardPrefab, _cardsContainer);
            _spawnedCards.Add(card);
        }
    }

    private bool IsItemUnlocked(ShopItemDataSO item, ProgressService progress)
    {
        return item.ItemType == ShopItemType.Cat
            ? progress.IsCatUnlocked(item.Id)
            : progress.IsBackgroundUnlocked(item.Id);
    }

    private bool IsItemSelected(ShopItemDataSO item, ProgressService progress)
    {
        return item.ItemType == ShopItemType.Cat
            ? progress.SelectedCatId == item.Id
            : progress.SelectedBackgroundId == item.Id;
    }

    private void HandleItemAction(ShopItemDataSO item)
    {
        WalletService wallet = GameRoot.Instance.WalletService;
        ProgressService progress = GameRoot.Instance.ProgressService;

        bool isUnlocked = IsItemUnlocked(item, progress);
        if (!isUnlocked && !wallet.TrySpendCoins(item.Price))
        {
            return;
        }

        if (item.ItemType == ShopItemType.Cat)
        {
            progress.UnlockAndSelectCat(item.Id);
        }
        else
        {
            progress.UnlockAndSelectBackground(item.Id);
            BackgroundSelectionChanged?.Invoke();
        }

        if (!isUnlocked)
        {
            ItemPurchased?.Invoke();
        }
        else
        {
            ItemSelected?.Invoke();
        }

        Refresh();
    }
}
