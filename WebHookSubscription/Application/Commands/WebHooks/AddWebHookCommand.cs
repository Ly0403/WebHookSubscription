using Dapper;
using MediatR;
using System.Data;
using WebHookSubscription.Domain.Entities;

namespace WebHookSubscription.Application.Commands.WebHooks;

public sealed record AddWebHookCommand(string Url, string Type) : IRequest<Guid>;

internal sealed class AddWebHookCommandHandler(IDbConnection connection)
    : IRequestHandler<AddWebHookCommand, Guid>
{
    public async Task<Guid> Handle(AddWebHookCommand request, CancellationToken cancellationToken)
    {
        var sql = @"INSERT INTO webhooks(id, type, url) VALUES(@Id, @Type, @Url)";

        Guid id = Guid.CreateVersion7();

        WebHook webHook = new()
        {
            Id = id.ToString(),
            Type = request.Type,
            Url = request.Url
        };

        await connection.ExecuteAsync(sql, webHook);

        return id;
    }
}
