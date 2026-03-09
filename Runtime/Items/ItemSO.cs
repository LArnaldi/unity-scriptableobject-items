using UnityEngine;

/// <summary>
/// Defines the category of an item. Used by InventoryManager to dispatch
/// items to the correct collection.
/// </summary>
public enum ItemType
{
    Weapon,
    Currency,
    KeyFragment,
    QuestItem,
    Equipment,
}

/// <summary>
/// Base ScriptableObject for all items in the game.
/// Derive from this class to create specific item types.
///
/// Create assets via: Assets → Create → Items → [type]
/// </summary>
public class ItemSO : ScriptableObject
{
    [Header("Item Info")]
    public string    ID;
    public string    itemName;
    public Sprite    icon;
    public ItemType  itemType;

    [TextArea]
    public string description;
}
