using Dapper;
using MediatR;
using System.Data;
using WebHookSubscription.Domain.Entities;

namespace WebHookSubscription.Application.Commands.Users;

public sealed record AddUserCommand(string Name) : IRequest<Guid>;

internal sealed class AddUserCommandHandler(IDbConnection connection)
    : IRequestHandler<AddUserCommand, Guid>
{
    public async Task<Guid> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        var sql = @"INSERT INTO users(id, name) VALUES(@Id, @Name)";

        Guid id = Guid.CreateVersion7();

        User user = new()
        {
            Id = id.ToString(),
            Name = request.Name
        };

        await connection.ExecuteAsync(sql, user);

        return id;
    }
}
