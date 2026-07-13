using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;

    [SerializeField] private CharacterController characterController;

    [SerializeField] private InteractionManager interactionManager;

    [SerializeField] private HeldItemController heldItemController;

    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private float throwForce = 10f;

    private Interactable currentTarget;

    private void Awake()
    {
        heldItemController = GetComponent<HeldItemController>();
    }

    public HeldItemController HeldItemController => heldItemController;

    private void Update()
    {
        DetectInteractable();

        bool ePressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        bool leftClickPressed =
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

        if (heldItemController.HeldItem == null)
        {
            // M�os vazias: E ou clique esquerdo pega no objeto
            if ((ePressed || leftClickPressed) && currentTarget != null)
            {
                PickUp(currentTarget);
            }
        }
        else
        {
            // Com objeto na m�o: E larga
            if (ePressed)
            {
                Drop();
            }
            // Com objeto na m�o: clique esquerdo atira
            else if (leftClickPressed)
            {
                Throw();
            }
        }
    }

    private void DetectInteractable()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            // GetComponentInParent (em vez de GetComponent) evita perder o
            // alvo quando o raycast acerta num collider filho (ex.: colliders
            // de malha de uma porta) que não tem o script Interactable
            // diretamente nele. Era isto que causava o "piscar" da caixa
            // ao mexer ligeiramente o rato sobre o mesmo objeto.
            currentTarget = hit.collider.GetComponentInParent<Interactable>();
        }
        else
        {
            currentTarget = null;
        }

        interactionManager.SetCurrentInteractable(currentTarget);
    }

    private void PickUp(Interactable item)
    {
        item.Interact(this);
    }

    private void Drop()
    {
        heldItemController.Drop();
    }

    private void Throw()
    {
        heldItemController.Throw(
            playerCamera.transform.forward,
            characterController.velocity,
            throwForce
        );
    }
}