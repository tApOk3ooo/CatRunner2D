using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader
{
    public const string MainMenuScene = "MainMenu";
    public const string GameplayScene = "Gameplay";

    public bool IsLoading {  get; private set; }

    public event Action<string> SceneLoadStarted;
    public event Action<string> SceneLoadCompleted;

    public async Awaitable LoadSceneAsync(string sceneName)
    {
        if (IsLoading)
        {
            return;
        }

        IsLoading = true;

        try
        {
            SceneLoadStarted?.Invoke(sceneName);

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

            if (operation != null)
            {
                await operation;
            }
            SceneLoadCompleted?.Invoke(sceneName);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
