using UnityEngine;

[CreateAssetMenu(fileName = "CatData", menuName = "Data/Cat")]
public class CatDataSO : ScriptableObject
{
    [field: SerializeField] public string Id { get; private set; } = "cat_default";
    [field: SerializeField] public string DisplayName { get; private set; } = "Базовый котик";
    [field: SerializeField] public int BaseRewardCoins { get; private set; } = 10;

    [Header("State Visuals")]
    [field: SerializeField] public Sprite NeutralSprite { get; private set; }
    [field: SerializeField] public Sprite HappySprite { get; private set; }
    [field: SerializeField] public Sprite AngrySprite { get; private set; }

    [Header("Problem Visuals")]
    [field: SerializeField] public Sprite HungrySprite { get; private set; }
    [field: SerializeField] public Sprite MessySprite { get; private set; }
    [field: SerializeField] public Sprite DirtySprite { get; private set; }

    public Sprite GetProblemSprite(CatProblemType problemType)
    {
        return problemType switch
        {
            CatProblemType.Hungry => HungrySprite,
            CatProblemType.Messy => MessySprite,
            CatProblemType.Dirty => DirtySprite,
            _ => NeutralSprite
        };
    }
}
