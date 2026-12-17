using UnityEngine;

public class RocketFuelSystem : MonoBehaviour
{
    [Min(1)] public int tankCapacity = 100;
    public int currentFuel;

    public int AddFuel(int amount)
    {
        int accepted = Mathf.Clamp(amount, 0, tankCapacity - currentFuel);
        currentFuel += accepted;
        return accepted;
    }

    public bool CanLaunch() => currentFuel > 0;

    public int ConsumeFuelForTestFlight()
    {
        int used = currentFuel;
        currentFuel = 0;
        return used;
    }
}
