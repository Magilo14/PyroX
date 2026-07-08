using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactionDistance = 3f;
    [SerializeField] private Transform holdPoint;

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

        Color rayColor = currentTarget != null
            ? Color.green
            : Color.red;

        Debug.DrawRay(
            playerCamera.transform.position,
            playerCamera.transform.forward * interactionDistance,
            rayColor
        );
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

        heldItem.Rigidbody.isKinematic = true;
        heldItem.Rigidbody.useGravity = false;
        heldItem.Collider.enabled = false;

        heldItem.transform.SetParent(holdPoint);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.localRotation = Quaternion.identity;
    }

    private void Drop()
    {
        InteractableItem itemToDrop = heldItem;
        heldItem = null;

        itemToDrop.transform.SetParent(null);

        itemToDrop.Collider.enabled = true;
        itemToDrop.Rigidbody.isKinematic = false;
        itemToDrop.Rigidbody.useGravity = true;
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