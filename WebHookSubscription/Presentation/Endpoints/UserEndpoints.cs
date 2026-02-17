using Carter;
using MediatR;
using WebHookSubscription.Application.Commands.Users;
using WebHookSubscription.Application.Queries.WebHooks;
using WebHookSubscription.Domain.Constants;
using WebHookSubscription.Domain.Entities;
using WebHookSubscription.Infrastructure.ExternalServices;

namespace WebHookSubscription.Presentation.Endpoints;

public sealed class UserEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/users", async (AddUserCommand request, ISender sender, WebhookService webhookService) =>
        {
            var response = await sender.Send(request);

            IEnumerable<WebHook> webhooks = await sender.Send(new GetWebHookByType(WebhookTypes.USERCREATED));

            await webhookService.SendWebHookAsync(webhooks, response);

            return response;
        });
    }
}
