using UnityEngine;

public class GameRoot : MonoBehaviour
{
    public static GameRoot Instance { get; private set; }
    public WalletService WalletService { get; private set; }
    public ProgressService ProgressService { get; private set; }
    public SaveService SaveService { get; private set; }
    public SceneLoader SceneLoader { get; private set; }
    public InputReader InputReader { get; private set; }
    public AudioService AudioService { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]

    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        var rootGame = new GameObject("[GameRoot]");
        Instance = rootGame.AddComponent<GameRoot>();
        DontDestroyOnLoad(rootGame);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        SaveService = new SaveService();
        WalletService = new WalletService(SaveService);
        ProgressService = new ProgressService(SaveService);
        SceneLoader = new SceneLoader();
        InputReader = new InputReader();
        AudioService = new AudioService(gameObject);
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveService?.Save();
        }
    }

    private void OnApplicationQuit()
    {
        SaveService?.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            InputReader?.Dispose();
            Instance = null;
        }
    }
}
