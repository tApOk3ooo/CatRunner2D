using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CatStatusView : MonoBehaviour
{
    [SerializeField] private Image _timerFillImage;
    [SerializeField] private TMP_Text _problemsText;

    private CatController _currentCat;
    private readonly StringBuilder _stringBuilder = new();

    private void Awake()
    {
        enabled = false;
    }

    public void Bind(CatController cat)
    {
        Unbind();
        _currentCat = cat;
        _currentCat.ProblemsUpdated += RefreshProblems;
        enabled = true;

        RefreshProblems();
        RefreshTimer();
    }

    public void Unbind()
    {
        if (_currentCat == null)
        {
            return;
        }

        _currentCat.ProblemsUpdated -= RefreshProblems;
        _currentCat = null;
        enabled = false;
    }

    private void Update()
    {
        RefreshTimer();
    }

    private void RefreshTimer()
    {
        _timerFillImage.fillAmount = _currentCat.NormalizedTime;
    }

    private void RefreshProblems()
    {
        _stringBuilder.Clear();
        var problems = _currentCat.Problems;

        for (int index = 0; index < problems.Count; index++)
        {
            CatProblemSlot slot = problems[index];
            string problemName = GetProblemDisplayName(slot.Type);
            string status = slot.IsResolved ? "Готово" : $"{Mathf.RoundToInt(slot.Progress * 100f)}%";
            _stringBuilder.Append(problemName).Append(": ").Append(status);

            if (index < problems.Count - 1)
            {
                _stringBuilder.Append("  |  ");
            }
        }

        _problemsText.text = _stringBuilder.ToString();
    }

    private static string GetProblemDisplayName(CatProblemType problemType)
    {
        return problemType switch
        {
            CatProblemType.Hungry => "Голодный",
            CatProblemType.Messy => "Растрёпанный",
            CatProblemType.Dirty => "Грязный",
            _ => string.Empty
        };
    }

    private void OnDisable()
    {
        Unbind();
    }
}
