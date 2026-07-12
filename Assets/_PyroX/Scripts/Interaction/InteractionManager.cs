using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private InteractionUI interactionUI;

    public Interactable CurrentInteractable { get; private set; }

    public void SetCurrentInteractable(Interactable interactable)
    {
        CurrentInteractable = interactable;

        if (CurrentInteractable == null)
        {
            interactionUI.Hide();
            return;
        }

        interactionUI.Show(
            "[E] Pick up",
            CurrentInteractable.InteractionPoint
        );
    }
}