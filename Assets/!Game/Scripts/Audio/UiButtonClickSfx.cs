using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class UiButtonClickSfx : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AudioConfigSO _audioConfig;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(HandleClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(HandleClicked);
    }

    private void HandleClicked()
    {
        GameRoot.Instance.AudioService.PlaySfx(_audioConfig.UiClickClip);
    }
}
