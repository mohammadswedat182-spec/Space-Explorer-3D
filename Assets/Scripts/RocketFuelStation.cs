using UnityEngine;

public class RocketFuelStation : MonoBehaviour
{
    public RocketFuelSystem rocket;
    public int transferAmount = 10;
    public float interactionDistance = 4f;
    PlayerInventory nearbyInventory;

    void Update()
    {
        if (nearbyInventory == null || rocket == null) return;
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetKeyDown(KeyCode.E)) Refuel();
#endif
    }

    void OnTriggerEnter(Collider other)
    {
        nearbyInventory = other.GetComponent<PlayerInventory>();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerInventory>() != null) nearbyInventory = null;
    }

    public void Refuel()
    {
        if (nearbyInventory == null || rocket == null) return;
        int moved = nearbyInventory.TransferToRocket(transferAmount);
        rocket.AddFuel(moved);
    }
}
