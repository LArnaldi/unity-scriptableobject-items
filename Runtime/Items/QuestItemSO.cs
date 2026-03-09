using UnityEngine;

/// <summary>
/// ScriptableObject definition for a quest-specific item.
/// Quest items are tracked in the inventory and can trigger quest updates
/// when collected (wire via InventoryManager.OnItemAdded or GameEvents).
///
/// Create asset: Assets → Create → Items → Quest Item
/// </summary>
[CreateAssetMenu(fileName = "New Quest Item", menuName = "Items/Quest Item")]
public class QuestItemSO : ItemSO
{
    [Header("Quest Item Details")]
    public string questName;

    private void OnEnable() => itemType = ItemType.QuestItem;
}
