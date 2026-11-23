using UnityEngine;

public class TriggerJump : TriggerCore
{
    [SerializeField]
    private float PowerJump = 20;

    protected override bool CanTouchTrigger(Actor toucher)
    {
        if (!base.CanTouchTrigger(toucher))
        {
            return false;
        }

        PlayerPawn player = toucher.GetComponent<PlayerPawn>();

        if (player == null)
        {
            return false;
        }

        if (player.Jump(PowerJump, true))
        {
            return true;
        }
            

        return false;
    }
}
