namespace AppCraft.Domain;

public class AppAction
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public int VersionNumber { get; set; }
    public string TableName { get; set; } = "";
    public string Fields { get; set; } = "[]";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}