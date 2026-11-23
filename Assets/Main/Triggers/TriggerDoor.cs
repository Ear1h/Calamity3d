using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    [SerializeField]
    private DoorController Door;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<CharacterController>(out _))
            return;

        Door.SetRange(true);
        Door.DoorTouchTrigger(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<CharacterController>(out _))
            return;

        Door.SetRange(false);
    }
} 

