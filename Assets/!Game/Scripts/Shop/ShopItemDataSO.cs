using UnityEngine;

[CreateAssetMenu(fileName = "ShopItem_New", menuName = "CatRunner2D/Shop Item Data")]
public class ShopItemDataSO : ScriptableObject
{
    [field: SerializeField] public string Id { get; private set; }
    [field: SerializeField] public string DisplayName { get; private set; }
    [field: SerializeField] public ShopItemType ItemType { get; private set; }
    [field: SerializeField, Min(0)] public int Price { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }

    [Header("Payload")]
    [field: SerializeField] public CatDataSO CatData { get; private set; }
    [field: SerializeField] public Sprite BackgroundSprite { get; private set; }
}
