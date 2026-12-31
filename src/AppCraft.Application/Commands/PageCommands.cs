using System.Text.Json;

namespace AppCraft.Application.Pages;

public record CreatePageCommand(Guid UserId, Guid ProjectId, string Name);

public record SaveLayoutCommand(Guid UserId, Guid ProjectId, Guid PageId, JsonElement Layout);

public record DeletePageCommand(Guid UserId, Guid ProjectId, Guid PageId);