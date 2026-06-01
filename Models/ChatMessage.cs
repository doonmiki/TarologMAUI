namespace TarologMAUI.Models;

public sealed class ChatMessage
{
    public required string Content { get; init; }
    public bool IsUser { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.Now;
}
