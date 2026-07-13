using UnityEngine;

public class PickupItem : Interactable
{
    public override void Interact(PlayerInteraction player)
    {
        string olazkapa = "Odeio Pretos";
        player.HeldItemController.PickUp(this);
    }
}