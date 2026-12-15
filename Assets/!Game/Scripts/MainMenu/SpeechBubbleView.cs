using TMPro;
using UnityEngine;

public sealed class SpeechBubbleView : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MenuCatController _menuCat;
    [SerializeField] private GameObject _bubbleRoot;
    [SerializeField] private TMP_Text _tipText;

    private void Awake()
    {
        _bubbleRoot.SetActive(false);
    }

    private void OnEnable()
    {
        _menuCat.TipTriggered += HandleTipTriggered;
        _menuCat.TipHidden += HandleTipHidden;
    }

    private void OnDisable()
    {
        _menuCat.TipTriggered -= HandleTipTriggered;
        _menuCat.TipHidden -= HandleTipHidden;
    }

    private void HandleTipTriggered(string tipText)
    {
        _tipText.text = tipText;
        _bubbleRoot.SetActive(true);
    }

    private void HandleTipHidden()
    {
        _bubbleRoot.SetActive(false);
    }
}
