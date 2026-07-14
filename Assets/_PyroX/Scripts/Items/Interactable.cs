using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Interactable : MonoBehaviour
{
    public Rigidbody Rigidbody { get; private set; }
    public Collider Collider { get; private set; }

    [SerializeField] private Transform interactionPoint;
    public Transform InteractionPoint => interactionPoint;

    [SerializeField] private InteractionAction interactionAction;

    public virtual InteractionAction GetInteractionAction()
    {
        return interactionAction;
    }

    public virtual void Interact(PlayerInteraction player)
    {
    }

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody>();
        Collider = GetComponent<Collider>();
    }
}