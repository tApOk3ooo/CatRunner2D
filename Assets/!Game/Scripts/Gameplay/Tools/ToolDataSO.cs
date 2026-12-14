using UnityEngine;

[CreateAssetMenu(fileName = "ToolData_New", menuName = "CatRunner2D/Tool Data")]
public class ToolDataSO : ScriptableObject
{
    [field: SerializeField] public CatProblemType ProblemType { get; private set; }
    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Баланс трения")]
    [field: SerializeField, Min(0.01f)] public float RubSensitivity { get; private set; } = 0.08f;
}
