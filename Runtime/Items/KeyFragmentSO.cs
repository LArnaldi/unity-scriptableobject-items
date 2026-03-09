using UnityEngine;

/// <summary>
/// ScriptableObject definition for a key fragment collectible.
/// Key fragments combine to form a complete key used to unlock areas or doors.
///
/// Create asset: Assets → Create → Items → Key Fragment
/// </summary>
[CreateAssetMenu(fileName = "New Key Fragment", menuName = "Items/Key Fragment")]
public class KeyFragmentSO : ItemSO
{
    [Header("Key Fragment Details")]
    public string fragmentOfKeyName;

    private void OnEnable() => itemType = ItemType.KeyFragment;
}
