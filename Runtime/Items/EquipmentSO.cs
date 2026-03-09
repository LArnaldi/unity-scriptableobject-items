using UnityEngine;

/// <summary>
/// ScriptableObject definition for an equipment item.
/// Equipment items typically unlock a melee attack ability.
///
/// Create asset: Assets → Create → Items → Equipment
/// </summary>
[CreateAssetMenu(fileName = "New Equipment", menuName = "Items/Equipment")]
public class EquipmentSO : ItemSO
{
    [Header("Equipment Details")]
    public string equipmentName;

    private void OnEnable() => itemType = ItemType.Equipment;
}
