using UnityEngine;

/// <summary>
/// ScriptableObject definition for a currency type.
/// The value field is the amount added/subtracted per pickup.
/// Supports multiple currency types (gold, gems, etc.) via separate SO assets.
///
/// Create asset: Assets → Create → Items → Currency
/// </summary>
[CreateAssetMenu(fileName = "New Currency", menuName = "Items/Currency")]
public class CurrencySO : ItemSO
{
    [Header("Currency Details")]
    public int value;

    private void OnEnable() => itemType = ItemType.Currency;
}
