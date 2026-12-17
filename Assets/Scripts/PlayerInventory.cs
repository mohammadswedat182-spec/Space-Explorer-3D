using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Min(1)] public int capacity = 30;
    public int blueCrystals;

    public bool TryAddCrystals(int amount)
    {
        if (amount <= 0) return false;
        int accepted = Mathf.Min(amount, capacity - blueCrystals);
        if (accepted <= 0) return false;
        blueCrystals += accepted;
        return true;
    }

    public int TransferToRocket(int requested)
    {
        int moved = Mathf.Clamp(requested, 0, blueCrystals);
        blueCrystals -= moved;
        return moved;
    }
}
