namespace EliteflowGlobal.WhatsApp
{
    public enum WhatsAppEventKind
    {
        Unknown,
        TextMessage,
        MediaMessage,
        StatusUpdate
    }

    public static class WhatsAppWebhook
    {
        public static WhatsAppEventKind Classify(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload)) return WhatsAppEventKind.Unknown;
            if (payload.Contains("\"statuses\"")) return WhatsAppEventKind.StatusUpdate;
            if (payload.Contains("\"type\":\"text\"")) return WhatsAppEventKind.TextMessage;
            if (payload.Contains("\"type\":\"image\"") || payload.Contains("\"type\":\"document\""))
                return WhatsAppEventKind.MediaMessage;
            return WhatsAppEventKind.Unknown;
        }

        public static bool IsStatus(string payload) =>
            Classify(payload) == WhatsAppEventKind.StatusUpdate;
    }
}
