namespace AppCraft.Domain;

public class AppRow
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public string TableName { get; set; } = "";
    public string Data { get; set; } = "{}"; // one saved form, as JSON
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}