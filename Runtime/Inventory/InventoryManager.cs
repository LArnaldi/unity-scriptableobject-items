using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Manages the player's inventory at runtime.
/// Tracks weapons, quest items, currency wallet, and equipped equipment.
///
/// Events fired by this manager (subscribe for UI updates, quest integration, etc.):
///   OnItemAdded(ItemSO)
///   OnItemRemoved(ItemSO)
///   OnCurrencyChanged(CurrencySO, int amount)
///   OnEquipmentEquipped(EquipmentSO)
///   OnWeaponAdded(WeaponSO)
///
/// [Portfolio Note] Original version depended on:
///   - GameEvents (global static bus)  → replaced with local Action events on this class
///   - UIDocument (Unity UI Toolkit)   → removed; subscribe to events above for UI updates
///
/// Usage:
///   InventoryManager.Instance.AddItem(myWeaponSO);
///   InventoryManager.Instance.OnWeaponAdded += HandleWeaponPickup;
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    // ─── Local events (no external bus dependency) ────────────────────────────

    /// <summary>Fired when any item is added to the inventory.</summary>
    public event Action<ItemSO> OnItemAdded;

    /// <summary>Fired when any item is removed from the inventory.</summary>
    public event Action<ItemSO> OnItemRemoved;

    /// <summary>Fired when currency amount changes. Amount can be negative (spend).</summary>
    public event Action<CurrencySO, int> OnCurrencyChanged;

    /// <summary>Fired when an equipment item is equipped.</summary>
    public event Action<EquipmentSO> OnEquipmentEquipped;

    /// <summary>Fired when a weapon is added to the weapons list.</summary>
    public event Action<WeaponSO> OnWeaponAdded;

    // ─── Data collections ─────────────────────────────────────────────────────

    private List<WeaponSO>               weapons           = new();
    private List<QuestItemSO>            questItems        = new();
    private Dictionary<CurrencySO, int>  wallet            = new();
    private EquipmentSO                  equippedEquipment;

    // ─── Unity lifecycle ──────────────────────────────────────────────────────

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ─── Public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Adds an item to the appropriate collection based on its ItemType.
    /// Fires OnItemAdded and the type-specific event.
    /// </summary>
    public void AddItem(ItemSO item)
    {
        switch (item.itemType)
        {
            case ItemType.QuestItem:
                questItems.Add(item as QuestItemSO);
                break;

            case ItemType.Currency:
                var currency = item as CurrencySO;
                AddCurrency(currency, currency.value);
                break;

            case ItemType.Equipment:
                equippedEquipment = item as EquipmentSO;
                OnEquipmentEquipped?.Invoke(equippedEquipment);
                break;

            case ItemType.Weapon:
                var weapon = item as WeaponSO;
                weapons.Add(weapon);
                OnWeaponAdded?.Invoke(weapon);
                break;
        }

        OnItemAdded?.Invoke(item);
    }

    /// <summary>Returns true if the given item SO is currently in the inventory.</summary>
    public bool HasItem(ItemSO item)
    {
        return item.itemType switch
        {
            ItemType.Weapon    => weapons.Contains(item as WeaponSO),
            ItemType.QuestItem => questItems.Contains(item as QuestItemSO),
            ItemType.Equipment => equippedEquipment == item as EquipmentSO,
            _                  => false
        };
    }

    /// <summary>Returns true if the inventory contains at least one item of the given type.</summary>
    public bool HasItemOfType(ItemType itemType)
    {
        return itemType switch
        {
            ItemType.Weapon    => weapons.Count > 0,
            ItemType.QuestItem => questItems.Count > 0,
            ItemType.Equipment => equippedEquipment != null,
            _                  => false
        };
    }

    /// <summary>Removes an item from the inventory if present. Fires OnItemRemoved.</summary>
    public void RemoveItem(ItemSO item)
    {
        if (!HasItem(item)) return;

        switch (item.itemType)
        {
            case ItemType.Weapon:    weapons.Remove(item as WeaponSO);        break;
            case ItemType.QuestItem: questItems.Remove(item as QuestItemSO);  break;
            case ItemType.Equipment: equippedEquipment = null;                break;
        }

        OnItemRemoved?.Invoke(item);
    }

    /// <summary>Adds the given amount of currency (negative values deduct).</summary>
    public void AddCurrency(CurrencySO currency, int amount)
    {
        if (wallet.ContainsKey(currency))
            wallet[currency] += amount;
        else
            wallet[currency] = amount;

        OnCurrencyChanged?.Invoke(currency, amount);
    }

    /// <summary>Spends currency if sufficient balance. Returns true on success.</summary>
    public bool TrySpendCurrency(CurrencySO currency, int amount)
    {
        if (!HasEnoughCurrency(currency, amount)) return false;
        wallet[currency] -= amount;
        OnCurrencyChanged?.Invoke(currency, -amount);
        return true;
    }

    public int  GetCurrencyAmount(CurrencySO currency) =>
        wallet.ContainsKey(currency) ? wallet[currency] : 0;

    public bool HasEnoughCurrency(CurrencySO currency, int amount) =>
        GetCurrencyAmount(currency) >= amount;

    public List<WeaponSO>    GetWeapons()    => weapons.ToList();
    public List<QuestItemSO> GetQuestItems() => questItems.ToList();
    public EquipmentSO       GetEquipment()  => equippedEquipment;
}
