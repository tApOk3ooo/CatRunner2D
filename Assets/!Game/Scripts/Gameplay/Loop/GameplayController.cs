using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class GameplayController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CatController _catPrefab;
    [SerializeField] private Transform _catSpawnAnchor;
    [SerializeField] private CatStatusView _catStatusView;
    [SerializeField] private ToolTrayController _toolTrayController;

    [Header("Configs")]
    [SerializeField] private DifficultyConfigSO _difficultyConfig;
    [SerializeField] private List<CatDataSO> _availableCats = new();

    private readonly CatProblemType[] _problemPool =
    {
        CatProblemType.Hungry,
        CatProblemType.Messy,
        CatProblemType.Dirty
    };
    private readonly List<CatProblemType> _selectedProblems = new(3);

    private CatController _currentCat;
    private bool _isGameOver;

    public int CurrentScore { get; private set; }
    public int MistakesCount { get; private set; }
    public int MaxMistakes => _difficultyConfig.MaxMistakes;

    public event Action<int> ScoreChanged;
    public event Action<int, int> MistakesChanged;
    public event Action<int, int> GameOver;

    private void Start()
    {
        CurrentScore = 0;
        MistakesCount = 0;
        _isGameOver = false;

        ScoreChanged?.Invoke(CurrentScore);
        MistakesChanged?.Invoke(MistakesCount, MaxMistakes);

        SpawnNextCat();
    }

    private void SpawnNextCat()
    {
        if (_isGameOver)
        {
            return;
        }

        CatDataSO catData = PickCatData();
        FillRandomProblems(_difficultyConfig.GetProblemsCount(CurrentScore));
        float timeLimit = _difficultyConfig.GetTimeLimit(CurrentScore);

        _currentCat = Instantiate(_catPrefab, _catSpawnAnchor.position, Quaternion.identity);
        _currentCat.Solved += HandleCatSolved;
        _currentCat.Failed += HandleCatFailed;
        _currentCat.Disappeared += HandleCatDisappeared;

        _currentCat.Setup(catData, _selectedProblems, timeLimit, _catSpawnAnchor.position);

        _catStatusView.Bind(_currentCat);
        _toolTrayController.SetActiveCat(_currentCat);
    }

    private void HandleCatSolved(CatController cat)
    {
        CurrentScore++;
        ScoreChanged?.Invoke(CurrentScore);

        GameRoot.Instance.WalletService.AddCoins(cat.RewardCoins);
    }

    private void HandleCatFailed(CatController cat)
    {
        MistakesCount++;
        MistakesChanged?.Invoke(MistakesCount, MaxMistakes);

        if (MistakesCount >= MaxMistakes)
        {
            TriggerGameOver();
        }
    }

    private void HandleCatDisappeared(CatController cat)
    {
        cat.Solved -= HandleCatSolved;
        cat.Failed -= HandleCatFailed;
        cat.Disappeared -= HandleCatDisappeared;

        _catStatusView.Unbind();
        _toolTrayController.SetActiveCat(null);
        Destroy(cat.gameObject);
        _currentCat = null;

        if (!_isGameOver)
        {
            SpawnNextCat();
        }
    }

    private void TriggerGameOver()
    {
        _isGameOver = true;
        _toolTrayController.SetAllToolsUnlocked(false);

        GameRoot.Instance.ProgressService.TryUpdateHighScore(CurrentScore);
        GameOver?.Invoke(CurrentScore, GameRoot.Instance.ProgressService.HighScore);
    }

    private CatDataSO PickCatData()
    {
        int randomIndex = UnityEngine.Random.Range(0, _availableCats.Count);
        return _availableCats[randomIndex];
    }

    private void FillRandomProblems(int count)
    {
        for (int index = _problemPool.Length - 1; index > 0; index--)
        {
            int swapIndex = UnityEngine.Random.Range(0, index + 1);
            (_problemPool[index], _problemPool[swapIndex]) = (_problemPool[swapIndex], _problemPool[index]);
        }

        _selectedProblems.Clear();
        int clampedCount = Mathf.Clamp(count, 1, _problemPool.Length);
        for (int index = 0; index < clampedCount; index++)
        {
            _selectedProblems.Add(_problemPool[index]);
        }
    }

    private void OnDestroy()
    {
        if (_currentCat != null)
        {
            _currentCat.Solved -= HandleCatSolved;
            _currentCat.Failed -= HandleCatFailed;
            _currentCat.Disappeared -= HandleCatDisappeared;
        }
    }
}
