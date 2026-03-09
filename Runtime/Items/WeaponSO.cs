using UnityEngine;

/// <summary>
/// ScriptableObject definition for a weapon item.
/// Stores all combat stats and the prefab reference for instantiation.
/// Supports dual-hand equipping via canEquipToRightHand / canEquipToLeftHand.
///
/// Create asset: Assets → Create → Items → Weapon
/// </summary>
[CreateAssetMenu(fileName = "New Weapon", menuName = "Items/Weapon")]
public class WeaponSO : ItemSO
{
    [Header("Weapon Stats")]
    public int     damage;
    public float   attackSpeed;
    public float   range;
    public Vector2 knockback;

    [Header("Weapon Prefab")]
    public GameObject weaponPrefab;

    [Header("Weapon Slot Compatibility")]
    public bool canEquipToRightHand = true;
    public bool canEquipToLeftHand  = true;

    private void OnEnable() => itemType = ItemType.Weapon;
}
