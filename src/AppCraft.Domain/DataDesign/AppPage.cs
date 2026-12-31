namespace AppCraft.Domain;

public class AppPage
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = "";
    public string Layout { get; set; } = "[]";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}