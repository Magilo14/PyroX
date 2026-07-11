using UnityEngine;

public class HeldItemController : MonoBehaviour
{
    [SerializeField] private Transform holdPoint;

    [SerializeField] private float holdForce = 25f;
    [SerializeField] private float holdDamping = 8f;
    [SerializeField] private float rotationForce = 15f;

    public PickupItem HeldItem { get; private set; }

    public void SetHeldItem(PickupItem item)
    {
        HeldItem = item;
    }

    public void PickUp(PickupItem item)
    {
        HeldItem = item;

        item.Rigidbody.linearVelocity = Vector3.zero;
        item.Rigidbody.angularVelocity = Vector3.zero;

        item.transform.SetParent(null);

        item.Rigidbody.isKinematic = false;
        item.Rigidbody.useGravity = false;
        item.Collider.enabled = true;

        item.Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;

        item.Rigidbody.linearDamping = holdDamping;
        item.Rigidbody.angularDamping = holdDamping;
    }

    public void Drop()
    {
        if (HeldItem == null)
            return;

        PickupItem item = HeldItem;
        HeldItem = null;

        item.transform.SetParent(null);

        item.Collider.enabled = true;
        item.Rigidbody.isKinematic = false;
        item.Rigidbody.useGravity = true;

        item.Rigidbody.linearDamping = 0f;
        item.Rigidbody.angularDamping = 0.05f;
    }

    public void Throw(Vector3 direction, Vector3 playerVelocity, float throwForce)
    {
        if (HeldItem == null)
            return;

        PickupItem item = HeldItem;
        HeldItem = null;

        item.transform.SetParent(null);

        item.Collider.enabled = true;
        item.Rigidbody.isKinematic = false;
        item.Rigidbody.useGravity = true;

        item.Rigidbody.linearDamping = 0f;
        item.Rigidbody.angularDamping = 0.05f;

        item.Rigidbody.linearVelocity =
            direction * throwForce +
            playerVelocity;
    }

    private void FixedUpdate()
    {
        if (HeldItem == null)
            return;

        Rigidbody rb = HeldItem.Rigidbody;

        Vector3 direction = holdPoint.position - rb.position;
        Vector3 targetVelocity = direction * holdForce;

        rb.linearVelocity = Vector3.Lerp(
            rb.linearVelocity,
            targetVelocity,
            holdDamping * Time.fixedDeltaTime
        );

        Quaternion targetRotation = Quaternion.identity;

        Quaternion rotationDifference =
            targetRotation * Quaternion.Inverse(rb.rotation);

        rotationDifference.ToAngleAxis(
            out float angle,
            out Vector3 axis
        );

        if (angle > 180f)
            angle -= 360f;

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
}