# Unity ScriptableObject Item System

**Unity 2022+** · **C#** · **ScriptableObject Architecture** · **Data-Driven Design**

A complete item system built entirely on Unity's `ScriptableObject` architecture. Items are data assets — no scene dependency, designer-friendly, and trivially extensible by adding new SO subclasses.

---

## Class Hierarchy

```
ScriptableObject
└── ItemSO (base: ID, name, icon, type, description)
    ├── WeaponSO     — damage, speed, range, knockback, prefab, hand compatibility
    ├── EquipmentSO  — equipment that unlocks melee abilities
    ├── CurrencySO   — currency type with a value-per-pickup
    ├── KeyFragmentSO— collectible fragment for area unlocking
    └── QuestItemSO  — item tied to a quest objective
```

---

## Why ScriptableObjects?

| Benefit | Detail |
|---|---|
| **No scene dependency** | Items exist as project assets, not in any scene hierarchy |
| **Designer-friendly** | Non-programmers can create and tune items in the Editor |
| **Asset references** | Drag-and-drop assignment anywhere — `[SerializeField] WeaponSO sword` |
| **Single source of truth** | Same SO instance used across inventory, pickups, UI, crafting |
| **No instantiation cost** | SOs are loaded once and shared by reference |

---

## How to Create Items

1. Right-click in the Project window
2. Navigate to **Create → Items → [type]**
3. Fill in the fields in the Inspector
4. Reference the asset from any MonoBehaviour or other SO

Available menu paths:
- `Items/Weapon`
- `Items/Equipment`
- `Items/Currency`
- `Items/Key Fragment`
- `Items/Quest Item`

---

## InventoryManager

Singleton that manages runtime item collections. No UI dependency — update your UI by subscribing to its events.

### Events

```csharp
InventoryManager.Instance.OnItemAdded       += item    => { };
InventoryManager.Instance.OnItemRemoved     += item    => { };
InventoryManager.Instance.OnCurrencyChanged += (so, n) => { };
InventoryManager.Instance.OnEquipmentEquipped += equipment => { };
InventoryManager.Instance.OnWeaponAdded     += weapon  => { };
```

### API

```csharp
InventoryManager.Instance.AddItem(itemSO);
InventoryManager.Instance.RemoveItem(itemSO);
InventoryManager.Instance.HasItem(itemSO);             // bool
InventoryManager.Instance.HasItemOfType(ItemType.Weapon); // bool
InventoryManager.Instance.TrySpendCurrency(coinsSO, 10);  // bool (spends if sufficient)
InventoryManager.Instance.GetCurrencyAmount(coinsSO);      // int
```

---

## How to Extend: Add a New Item Type

1. Create a new class inheriting from `ItemSO`:

```csharp
[CreateAssetMenu(fileName = "New Armor", menuName = "Items/Armor")]
public class ArmorSO : ItemSO
{
    [Header("Armor Stats")]
    public int defense;
    public float damageReduction;

    private void OnEnable() => itemType = ItemType.Armor; // add to ItemType enum
}
```

2. Add `Armor` to the `ItemType` enum in `ItemSO.cs`.

3. Handle it in `InventoryManager.AddItem()`:

```csharp
case ItemType.Armor:
    equippedArmor = item as ArmorSO;
    OnArmorEquipped?.Invoke(equippedArmor);
    break;
```

---

## Example Usage

See `Examples/ItemDatabase_Example.cs` — attach it to any GameObject, assign SO assets in the Inspector, and check the Console to see events firing.

---

## Requirements

- Unity 2022.3+
- No third-party dependencies
