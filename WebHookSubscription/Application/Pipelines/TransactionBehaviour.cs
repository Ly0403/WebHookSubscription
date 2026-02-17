using MediatR;
using System.Data;

namespace WebHookSubscription.Application.Pipelines;

public sealed class TransactionBehaviour<TRequest, TResponse>(IDbConnection connection)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next, 
        CancellationToken cancellationToken)
    {
        var className = typeof(TRequest).Name;
        if(!className.EndsWith("Command"))
            return await next(cancellationToken);

        using var transaction = connection.BeginTransaction();
        var response = await next(cancellationToken);
        try
        {
            transaction.Commit();
        }
        catch (Exception ex) { 
            Console.WriteLine(ex.Message);
            transaction.Rollback();
        }

        return response;
    }
}
