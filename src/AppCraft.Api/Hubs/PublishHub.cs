using AppCraft.Api.Controllers;
using AppCraft.Application;
using AppCraft.Application.Publishing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AppCraft.Api.Hubs;

[Authorize]
public class PublishHub(ICommandHandler<PublishCommand, Result<int>> handler) : Hub
{
    public async Task Publish(Guid projectId, bool force)
    {
        Task Log(string line) => Clients.Caller.SendAsync("log", line);

        var command = new PublishCommand(Context.User!.UserId(), projectId, Log, force);
        var result = await handler.Handle(command, Context.ConnectionAborted);

        await Log(result.Error ?? $"Published version {result.Value}!");
    }
}