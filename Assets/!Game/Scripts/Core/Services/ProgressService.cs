using System;
using UnityEngine;

public class ProgressService
{
    private readonly SaveService _saveService;

    public int HighScore => _saveService.Data.HighScore;
    public bool IsTutorialCompleted => _saveService.Data.IsTutorialCompleted;
    public string SelectedCatId => _saveService.Data.SelectedCatId;
    public string SelectedBackgroundId => _saveService.Data.SelectedBackgroundId;

    public event Action<int> HighScoreChanged;

    public ProgressService(SaveService saveService)
    {
        _saveService = saveService;
    }

    public bool TryUpdateHighScore(int score)
    {
        if (score <= _saveService.Data.HighScore)
        {
            return false;
        }

        _saveService.Data.HighScore = score;
        _saveService.Save();
        HighScoreChanged?.Invoke(score);
        return true;
    }

    public void CompleteTutorial()
    {
        if (_saveService.Data.IsTutorialCompleted)
        {
            return;
        }

        _saveService.Data.IsTutorialCompleted = true;
        _saveService.Save();
    }

    public bool IsCatUnlocked(string catId) =>
        _saveService.Data.UnlockedCatIds.Contains(catId);

    public bool IsBackgroundUnlocked(string bgId) =>
        _saveService.Data.UnlockedBackgroundIds.Contains(bgId);

    public void UnlockAndSelectCat(string catId)
    {
        if (!IsCatUnlocked(catId))
        {
            _saveService.Data.UnlockedCatIds.Add(catId);
        }

        _saveService.Data.SelectedCatId = catId;
        _saveService.Save();
    }

    public void UnlockAndSelectBackground(string bgId)
    {
        if (!IsBackgroundUnlocked(bgId))
        {
            _saveService.Data.UnlockedBackgroundIds.Add(bgId);
        }

        _saveService.Data.SelectedBackgroundId = bgId;
        _saveService.Save();
    }
}
