using UnityEngine;

public class TriggerOnce: TriggerCore
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerPawn player = other.GetComponent<PlayerPawn>();
        if (player != null)
        {
            UseTargets(this, this.Activator);
            FreeEdict(this);
        }
    }
}
