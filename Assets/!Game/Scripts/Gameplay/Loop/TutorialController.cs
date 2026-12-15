using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class TutorialController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CatController _catPrefab;
    [SerializeField] private Transform _catSpawnAnchor;
    [SerializeField] private CatStatusView _catStatusView;
    [SerializeField] private ToolTrayController _toolTrayController;
    [SerializeField] private CatDataSO _tutorialCatData;
    [SerializeField] private GameObject _hintBubbleRoot;
    [SerializeField] private TMP_Text _hintText;

    private readonly CatProblemType[] _steps =
    {
        CatProblemType.Hungry,
        CatProblemType.Messy,
        CatProblemType.Dirty
    };

    private readonly string[] _stepHints =
    {
        "Я голодный! Потяни рыбку снизу и поводи по мне!",
        "Теперь я растрёпан! Поводи расчёской!",
        "И напоследок - помой меня мылом!"
    };

    private CatController _tutorialCat;
    private int _currentStepIndex;

    public event Action TutorialCompleted;

    public void BeginTutorial()
    {
        _currentStepIndex = 0;
        _hintBubbleRoot.SetActive(true);

        _toolTrayController.SetAllToolsUnlocked(false);
        _toolTrayController.SetToolUnlocked(_steps[0], true);
        _hintText.text = _stepHints[0];

        _tutorialCat = Instantiate(_catPrefab, _catSpawnAnchor.position, Quaternion.identity);
        _tutorialCat.ProblemResolved += HandleProblemResolved;
        _tutorialCat.Disappeared += HandleCatDisappeared;

        _tutorialCat.Setup(_tutorialCatData, new List<CatProblemType>(_steps), 999f, _catSpawnAnchor.position);
        _catStatusView.Bind(_tutorialCat);
        _toolTrayController.SetActiveCat(_tutorialCat);
    }

    private void HandleProblemResolved(CatProblemType resolvedType)
    {
        _currentStepIndex++;
        if (_currentStepIndex >= _steps.Length)
        {
            _hintBubbleRoot.SetActive(false);
            return;
        }

        _toolTrayController.SetToolUnlocked(_steps[_currentStepIndex], true);
        _hintText.text = _stepHints[_currentStepIndex];
    }

    private void HandleCatDisappeared(CatController cat)
    {
        cat.ProblemResolved -= HandleProblemResolved;
        cat.Disappeared -= HandleCatDisappeared;

        _catStatusView.Unbind();
        _toolTrayController.SetActiveCat(null);
        Destroy(cat.gameObject);
        _tutorialCat = null;

        GameRoot.Instance.ProgressService.CompleteTutorial();
        _toolTrayController.SetAllToolsUnlocked(true);
        TutorialCompleted?.Invoke();
    }
}
