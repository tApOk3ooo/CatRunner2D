using UnityEngine;

[CreateAssetMenu(fileName = "CatData_New", menuName = "CatRunner2D/Cat Data")]
public class CatDataSO : ScriptableObject
{
    [field: SerializeField] public string Id { get; private set; } = "cat_default";
    [field: SerializeField] public string DisplayName { get; private set; } = "Базовый котик";
    [field: SerializeField] public int BaseRewardCoins { get; private set; } = 10;

    [Header("Визуал состояний")]
    [field: SerializeField] public Sprite NeutralSprite { get; private set; }
    [field: SerializeField] public Sprite HappySprite { get; private set; }
    [field: SerializeField] public Sprite AngrySprite { get; private set; }
}
