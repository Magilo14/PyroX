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

    private InteractableItem currentTarget;
    private InteractableItem heldItem;

    private void Update()
    {
        DetectInteractable();

        bool interactPressed =
            (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
            (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

        if (interactPressed && currentTarget != null)
        {
            if (heldItem == null)
            {
                PickUp(currentTarget);
            }
            else
            {
                Swap(currentTarget);
            }
        }

        bool dropPressed =
            Keyboard.current != null &&
            Keyboard.current.qKey.wasPressedThisFrame;

        if (dropPressed && heldItem != null)
        {
            Drop();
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
  
    private void Swap(InteractableItem newItem)
    {
        Vector3 newItemPosition = newItem.transform.position;
        Quaternion newItemRotation = newItem.transform.rotation;

        Vector3 newItemVelocity = newItem.Rigidbody.linearVelocity;
        Vector3 newItemAngularVelocity = newItem.Rigidbody.angularVelocity;

        InteractableItem oldItem = heldItem;

        oldItem.transform.SetParent(null);
        oldItem.transform.position = newItemPosition;
        oldItem.transform.rotation = newItemRotation;

        oldItem.Collider.enabled = true;
        oldItem.Rigidbody.isKinematic = false;
        oldItem.Rigidbody.useGravity = true;

        oldItem.Rigidbody.linearVelocity = newItemVelocity;
        oldItem.Rigidbody.angularVelocity = newItemAngularVelocity;

        PickUp(newItem);
    }
}