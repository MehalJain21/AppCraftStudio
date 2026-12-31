using System.Text.RegularExpressions;
using AppCraft.Domain;

namespace AppCraft.Application.Tables;

public class CreateFieldHandler(IFieldWriter fields)
    : ICommandHandler<CreateFieldCommand, Result<Guid>>
{
    private static readonly string[] Types = ["Text", "Number", "Decimal", "YesNo", "Date"];

    public async Task<Result<Guid>> Handle(CreateFieldCommand command, CancellationToken ct)
    {
        var name = command.Name?.Trim() ?? "";

        if (!Regex.IsMatch(name, "^[A-Za-z][A-Za-z0-9_]{0,49}$"))
            return new(default, "Start with a letter. Use only letters, numbers and _.");
        if (name.Equals("id", StringComparison.OrdinalIgnoreCase))
            return new(default, "Id is added automatically.");
        if (!Types.Contains(command.Type))
            return new(default, "Type must be Text, Number, Decimal, YesNo or Date.");
        if (command.MaxLength is < 1 or > 4000)
            return new(default, "Max length must be between 1 and 4000.");
        if (!await fields.CanEdit(command.TableId, command.UserId, ct))
            return new(default, "You cannot edit this table.");
        if (await fields.NameExists(command.TableId, name, ct))
            return new(default, "A field with this name already exists.");

        var field = new AppField
        {
            TableId = command.TableId,
            Name = name,
            Type = command.Type,
            IsRequired = command.IsRequired,
            IsUnique = command.IsUnique,
            MaxLength = command.Type == "Text" ? command.MaxLength : null
        };
        await fields.Add(field, ct);

        return new(field.Id);
    }
}

public class ListFieldsHandler(IFieldReader fields)
    : IQueryHandler<ListFieldsQuery, IEnumerable<FieldItem>>
{
    public Task<IEnumerable<FieldItem>> Handle(ListFieldsQuery query, CancellationToken ct) =>
        fields.Fields(query.TableId, query.UserId, ct);
}