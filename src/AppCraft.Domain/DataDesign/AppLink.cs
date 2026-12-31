namespace AppCraft.Domain;

public class AppLink
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid FromTableId { get; set; }
    public Guid ToTableId { get; set; }
    public string Type { get; set; } = "OneToMany"; // OneToMany, ManyToMany
}