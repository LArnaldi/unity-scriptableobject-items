using UnityEngine;

/// <summary>
/// Example MonoBehaviour showing how to reference and use the item SO system.
///
/// Attach this to any GameObject in the scene to test the inventory.
/// Drag ScriptableObject assets into the Inspector fields.
/// </summary>
public class ItemDatabase_Example : MonoBehaviour
{
    [Header("Example Item References (drag SO assets here)")]
    [SerializeField] private WeaponSO      exampleWeapon;
    [SerializeField] private CurrencySO    exampleCurrency;
    [SerializeField] private EquipmentSO   exampleEquipment;
    [SerializeField] private QuestItemSO   exampleQuestItem;

    private void Start()
    {
        // Subscribe to inventory events
        InventoryManager.Instance.OnItemAdded          += OnItemAdded;
        InventoryManager.Instance.OnCurrencyChanged    += OnCurrencyChanged;
        InventoryManager.Instance.OnEquipmentEquipped  += OnEquipmentEquipped;
        InventoryManager.Instance.OnWeaponAdded        += OnWeaponAdded;

        // Simulate picking up items
        if (exampleWeapon    != null) InventoryManager.Instance.AddItem(exampleWeapon);
        if (exampleCurrency  != null) InventoryManager.Instance.AddItem(exampleCurrency);
        if (exampleEquipment != null) InventoryManager.Instance.AddItem(exampleEquipment);
        if (exampleQuestItem != null) InventoryManager.Instance.AddItem(exampleQuestItem);
    }

    private void OnDestroy()
    {
        // Always unsubscribe to avoid memory leaks
        if (InventoryManager.Instance == null) return;
        InventoryManager.Instance.OnItemAdded          -= OnItemAdded;
        InventoryManager.Instance.OnCurrencyChanged    -= OnCurrencyChanged;
        InventoryManager.Instance.OnEquipmentEquipped  -= OnEquipmentEquipped;
        InventoryManager.Instance.OnWeaponAdded        -= OnWeaponAdded;
    }

    private void OnItemAdded(ItemSO item)
    {
        Debug.Log($"[Example] Item added: {item.itemName} (type: {item.itemType})");
    }

    private void OnCurrencyChanged(CurrencySO currency, int amount)
    {
        int total = InventoryManager.Instance.GetCurrencyAmount(currency);
        Debug.Log($"[Example] {currency.itemName}: {(amount >= 0 ? "+" : "")}{amount} = {total}");
    }

    private void OnEquipmentEquipped(EquipmentSO equipment)
    {
        Debug.Log($"[Example] Equipment equipped: {equipment.equipmentName}");
    }

    private void OnWeaponAdded(WeaponSO weapon)
    {
        Debug.Log($"[Example] Weapon added: {weapon.itemName} (dmg: {weapon.damage})");
    }
}
