namespace ChatApp.Domain.Entities;

public class Message
{
    public const int MaxLength = 2000;

    public long Id { get; set; }
    public int RoomId { get; set; }
    public Guid UserId { get; set; }
    public User? User { get; set; }
    public required string Text { get; set; }
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
}
