namespace AppCraft.Domain;

public class AppField
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TableId { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "Text"; // Text, Number, Decimal, YesNo, Date

    // rules
    public bool IsRequired { get; set; }
    public bool IsUnique { get; set; }
    public int? MaxLength { get; set; }
}