using UnityEngine;

[CreateAssetMenu(fileName = "DifficultyConfig", menuName = "CatRunner2D/Difficulty Config")]
public class DifficultyConfigSO : ScriptableObject
{
    [Header("Cat Timer")]
    [field: SerializeField] public float BaseTimeLimit { get; private set; } = 10f;
    [field: SerializeField] public float MinTimeLimit { get; private set; } = 4f;
    [field: SerializeField] public float TimeDecreasePerScore { get; private set; } = 0.25f;

    [Header("Problems Count")]
    [field: SerializeField] public int TwoProblemsScoreThreshold { get; private set; } = 4;
    [field: SerializeField] public int ThreeProblemsScoreThreshold { get; private set; } = 10;

    [Header("Mistakes")]
    [field: SerializeField] public int MaxMistakes { get; private set; } = 2;

    public float GetTimeLimit(int score)
    {
        float time = BaseTimeLimit - score * TimeDecreasePerScore;
        return Mathf.Max(MinTimeLimit, time);
    }

    public int GetProblemsCount(int score)
    {
        if (score >= ThreeProblemsScoreThreshold)
        {
            return Random.Range(2, 4);
        }

        if (score >= TwoProblemsScoreThreshold)
        {
            return Random.Range(1, 3);
        }

        return 1;
    }
}
