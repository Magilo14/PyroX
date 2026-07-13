using UnityEngine;

public class PickupItem : Interactable
{
    public override void Interact(PlayerInteraction player)
    {
        player.HeldItemController.PickUp(this);
    }
}