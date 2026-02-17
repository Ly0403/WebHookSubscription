using Dapper;
using MediatR;
using System.Data;
using WebHookSubscription.Domain.Entities;

namespace WebHookSubscription.Application.Queries.WebHooks;

public sealed record GetWebHookByType(string Type) : IRequest<IEnumerable<WebHook>>;

internal sealed class GetWebHookByTypeHandler
    (IDbConnection connection)
    : IRequestHandler<GetWebHookByType, IEnumerable<WebHook>>
{
    public async Task<IEnumerable<WebHook>> Handle(GetWebHookByType request, CancellationToken cancellationToken)
    {
        var sql = "SELECT * FROM webhooks WHERE type = @Type";

        IEnumerable<WebHook> response = await connection.QueryAsync<WebHook>(sql, new { request.Type });

        return response;
    }
}