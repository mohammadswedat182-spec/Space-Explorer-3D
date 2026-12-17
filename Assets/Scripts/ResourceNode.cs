using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    [Min(1)] public int crystalAmount = 3;
    bool collected;

    public bool Collect(PlayerInventory inventory)
    {
        if (collected || inventory == null) return false;
        if (!inventory.TryAddCrystals(crystalAmount)) return false;
        collected = true;
        gameObject.SetActive(false);
        return true;
    }
}
