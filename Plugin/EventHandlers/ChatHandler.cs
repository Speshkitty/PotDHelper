namespace PotDHelper.EventHandlers
{
    internal class ChatHandler
    {
        internal static void ChatMessage(Dalamud.Game.Text.XivChatType type, uint senderId, ref Dalamud.Game.Text.SeStringHandling.SeString sender, ref Dalamud.Game.Text.SeStringHandling.SeString message, ref bool isHandled)
        {
            if (((int)type).Equals(2105) && message.TextValue.StartsWith("Floor "))
            {
                Plugin.SilverChests.Clear();
                Plugin.ProcessedHidden.Clear();
            }
        }
    }
}
