using System.Collections.Generic;
using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    [SerializeField] private InteractionUI interactionUI;
    [SerializeField] private string interactKeyLabel;

    // Mapeamento simples enum -> texto. Usa as constantes de
    // LocalizationKeys.Interaction como referência, para ser fácil de
    // trocar depois por um lookup real numa String Table.
    private static readonly Dictionary<InteractionAction, string> ActionLabels =
        new Dictionary<InteractionAction, string>
        {
            { InteractionAction.PickUp, "Pick up" },
            { InteractionAction.Use,    "Use" },
            { InteractionAction.Open,   "Open" },
            { InteractionAction.Close,  "Close" },
            { InteractionAction.Place,  "Place" },
        };

    public Interactable CurrentInteractable { get; private set; }

    public void SetCurrentInteractable(Interactable interactable)
    {
        // Evita reprocessar/reenviar o mesmo alvo a cada frame.
        if (CurrentInteractable == interactable)
        {
            // Mesmo sem trocar de alvo, o texto pode ter mudado
            // (ex.: uma porta que passou de "Open" para "Close").
            RefreshCurrentPrompt();
            return;
        }

        CurrentInteractable = interactable;

        if (CurrentInteractable == null)
        {
            interactionUI.Hide();
            return;
        }

        ShowPromptFor(CurrentInteractable);
    }

    private void RefreshCurrentPrompt()
    {
        if (CurrentInteractable != null)
            ShowPromptFor(CurrentInteractable);
    }

    private void ShowPromptFor(Interactable interactable)
    {
        // Fallback: se o objeto não tiver um Interaction Point atribuído
        // no Inspector, usa o próprio transform em vez de deixar cair a null
        // (era isto que fazia a caixa nunca aparecer nesses objetos).
        Transform point = interactable.InteractionPoint != null
            ? interactable.InteractionPoint
            : interactable.transform;

        interactionUI.Show(interactKeyLabel, GetLabel(interactable), point);
    }

    private string GetLabel(Interactable interactable)
    {
        InteractionAction action = interactable.GetInteractionAction();

        return ActionLabels.TryGetValue(action, out string label)
            ? label
            : action.ToString();
    }
}