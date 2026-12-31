namespace AppCraft.Domain;

public class PublishFailure
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Message { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}