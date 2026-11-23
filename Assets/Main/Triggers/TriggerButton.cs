using UnityEngine;

public class ButtonTrigger : MonoBehaviour
{
    [SerializeField]
    private ButtonController Button;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<CharacterController>(out CharacterController controller))
        {
            Button.ButtonTouchTrigger(other);
        }
    }
}

