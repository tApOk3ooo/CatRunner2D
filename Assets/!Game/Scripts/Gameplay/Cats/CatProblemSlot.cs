using System;

[Serializable]
public sealed class CatProblemSlot
{
    public CatProblemType Type { get; }
    public float Progress { get; private set; }
    public bool IsResolved => Progress >= 1f;

    public CatProblemSlot(CatProblemType type)
    {
        Type = type;
        Progress = 0f;
    }

    public void AddProgress(float delta)
    {
        if (IsResolved || delta <= 0f)
        {
            return;
        }

        Progress = Progress + delta >= 1f ? 1f : Progress + delta;
    }
}
