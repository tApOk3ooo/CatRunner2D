using UnityEngine;

[CreateAssetMenu(fileName = "AudioConfig", menuName = "CatRunner2D/Audio Config")]
public class AudioConfigSO : ScriptableObject
{
    [Header("Music")]
    [field: SerializeField] public AudioClip MainMenuMusic { get; private set; }
    [field: SerializeField] public AudioClip GameplayMusic { get; private set; }
    [field: SerializeField] public AudioClip ShopMusic { get; private set; }

    [Header("Cat & Tools SFX")]
    [field: SerializeField] public AudioClip MenuCatTapClip { get; private set; }
    [field: SerializeField] public AudioClip ToolGrabClip { get; private set; }
    [field: SerializeField] public AudioClip ToolReleaseClip { get; private set; }
    [field: SerializeField] public AudioClip RubFeedClip { get; private set; }
    [field: SerializeField] public AudioClip RubBrushClip { get; private set; }
    [field: SerializeField] public AudioClip RubWashClip { get; private set; }
    [field: SerializeField] public AudioClip CatPurrClip { get; private set; }

    [Header("Errors & Timer SFX")]
    [field: SerializeField] public AudioClip WrongToolClip { get; private set; }
    [field: SerializeField] public AudioClip TimerTickClip { get; private set; }
    [field: SerializeField] public AudioClip TimerExpiredClip { get; private set; }
    [field: SerializeField] public AudioClip GameOverClip { get; private set; }

    [Header("UI & Shop SFX")]
    [field: SerializeField] public AudioClip UiClickClip { get; private set; }
    [field: SerializeField] public AudioClip PurchaseClip { get; private set; }
}
