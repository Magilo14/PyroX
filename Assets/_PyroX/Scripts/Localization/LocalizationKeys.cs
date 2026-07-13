using UnityEngine;

public static class LocalizationKeys
{
    public static class Tables
    {
        public const string Interaction = "Interaction";
    }

    public static class Interaction
    {
        public const string PickUp = "pick_up";
        public const string Drop = "drop";
        public const string Throw = "throw";
        public const string Place = "place";
        public const string Open = "open";
        public const string Close = "close";
        public const string Use = "use";
        public const string Inspect = "inspect";
        public const string Store = "store";
    }

    public static string GetInteractionKey(InteractionAction action)
    {
        return action switch
        {
            InteractionAction.PickUp => Interaction.PickUp,
            InteractionAction.Use => Interaction.Use,
            InteractionAction.Open => Interaction.Open,
            InteractionAction.Close => Interaction.Close,
            InteractionAction.Place => Interaction.Place,

            _ => string.Empty
        };
    }
}
