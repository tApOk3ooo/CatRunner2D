using UnityEngine;

public sealed class MainMenuAudioBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioConfigSO _audioConfig;
    [SerializeField] private MenuCatController _menuCat;

    private void Start()
    {
        GameRoot.Instance.AudioService.PlayMusic(_audioConfig.MainMenuMusic);
    }

    private void OnEnable()
    {
        _menuCat.TipTriggered += HandleTipTriggered;
    }

    private void OnDisable()
    {
        _menuCat.TipTriggered -= HandleTipTriggered;
    }

    private void HandleTipTriggered(string tipText)
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.MenuCatTapClip);
    }
}
