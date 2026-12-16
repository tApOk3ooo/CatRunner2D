using UnityEngine;

public sealed class MainMenuAudioBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioConfigSO _audioConfig;
    [SerializeField] private MenuCatController _menuCat;
    [SerializeField] private ShopPanelView _shopPanel;

    private void Start()
    {
        GameRoot.Instance.AudioService.PlayMusic(_audioConfig.MainMenuMusic);
    }

    private void OnEnable()
    {
        _menuCat.TipTriggered += HandleTipTriggered;
        _shopPanel.Opened += HandleShopOpened;
        _shopPanel.Closed += HandleShopClosed;
        _shopPanel.ItemPurchased += HandleItemPurchased;
        _shopPanel.ItemSelected += HandleItemSelected;
    }

    private void OnDisable()
    {
        _menuCat.TipTriggered -= HandleTipTriggered;
        _shopPanel.Opened -= HandleShopOpened;
        _shopPanel.Closed -= HandleShopClosed;
        _shopPanel.ItemPurchased -= HandleItemPurchased;
        _shopPanel.ItemSelected -= HandleItemSelected;
    }

    private void HandleTipTriggered(string tipText)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.MenuCatTapClip);
    }

    private void HandleShopOpened()
    {
        GameRoot.Instance.AudioService.PlayMusic(_audioConfig.ShopMusic);
    }

    private void HandleShopClosed()
    {
        GameRoot.Instance.AudioService.PlayMusic(_audioConfig.MainMenuMusic);
    }

    private void HandleItemPurchased()
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.PurchaseClip);
    }

    private void HandleItemSelected()
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.UiClickClip);
    }
}
