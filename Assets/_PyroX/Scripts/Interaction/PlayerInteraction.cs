using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float holdForce = 25f;
    [SerializeField] private float holdDamping = 8f;
    [SerializeField] private float rotationForce = 15f;
    [SerializeField] private float throwForce = 10f;
    [SerializeField] private CharacterController characterController;

    private InteractableItem currentTarget;
    private InteractableItem heldItem;

    private void Update()
    {
        DetectInteractable();

        bool ePressed =
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame;

        bool leftClickPressed =
            Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame;

        if (heldItem == null)
        {
            // Mãos vazias: E ou clique esquerdo pega no objeto
            if ((ePressed || leftClickPressed) && currentTarget != null)
            {
                PickUp(currentTarget);
            }
        }
        else
        {
            // Com objeto na mão: E larga
            if (ePressed)
            {
                Drop();
            }
            // Com objeto na mão: clique esquerdo atira
            else if (leftClickPressed)
            {
                Throw();
            }
        }
    }

    private void FixedUpdate()
    {
        if (heldItem == null)
            return;

        Rigidbody rb = heldItem.Rigidbody;

        // Seguir o HoldPoint
        Vector3 direction = holdPoint.position - rb.position;

        Vector3 targetVelocity = direction * holdForce;

        rb.linearVelocity = Vector3.Lerp(
            rb.linearVelocity,
            targetVelocity,
            holdDamping * Time.fixedDeltaTime
        );

        // Tentar ficar sempre direito
        Quaternion targetRotation = Quaternion.identity;

        Quaternion rotationDifference =
            targetRotation * Quaternion.Inverse(rb.rotation);

        rotationDifference.ToAngleAxis(
            out float angle,
            out Vector3 axis
        );

        if (angle > 180f)
        {
            angle -= 360f;
        }

        if (Mathf.Abs(angle) > 0.01f)
        {
            Vector3 targetAngularVelocity =
                axis.normalized *
                angle *
                Mathf.Deg2Rad *
                rotationForce;

            rb.angularVelocity = Vector3.Lerp(
                rb.angularVelocity,
                targetAngularVelocity,
                holdDamping * Time.fixedDeltaTime
            );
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
            currentTarget = hit.collider.GetComponent<InteractableItem>();
        }
        else
        {
            currentTarget = null;
        }
    }

    private void PickUp(InteractableItem item)
    {
        heldItem = item;

        heldItem.transform.SetParent(null);

        heldItem.Rigidbody.isKinematic = false;
        heldItem.Rigidbody.useGravity = false;
        heldItem.Collider.enabled = true;

        heldItem.Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;

        heldItem.Rigidbody.linearDamping = 8f;
        heldItem.Rigidbody.angularDamping = 8f;
    }

    private void Drop()
    {
        InteractableItem itemToDrop = heldItem;
        heldItem = null;

        itemToDrop.transform.SetParent(null);

        itemToDrop.Collider.enabled = true;
        itemToDrop.Rigidbody.isKinematic = false;
        itemToDrop.Rigidbody.useGravity = true;

        itemToDrop.Rigidbody.linearDamping = 0f;
        itemToDrop.Rigidbody.angularDamping = 0.05f;
    }

    private void Throw()
    {
        InteractableItem itemToThrow = heldItem;
        heldItem = null;

        itemToThrow.transform.SetParent(null);

        itemToThrow.Collider.enabled = true;
        itemToThrow.Rigidbody.isKinematic = false;
        itemToThrow.Rigidbody.useGravity = true;

        itemToThrow.Rigidbody.linearDamping = 0f;
        itemToThrow.Rigidbody.angularDamping = 0.05f;

        Vector3 playerVelocity =
            characterController.velocity;

        itemToThrow.Rigidbody.linearVelocity =
            playerCamera.transform.forward * throwForce +
            playerVelocity;
    }
}