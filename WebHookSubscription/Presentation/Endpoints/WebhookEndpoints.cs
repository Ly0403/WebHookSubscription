using Carter;
using MediatR;
using WebHookSubscription.Application.Commands.WebHooks;

namespace WebHookSubscription.Presentation.Endpoints;

public sealed class WebhookEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/webhook", async (AddWebHookCommand request, ISender sender) =>
        {
            var response = await sender.Send(request);
            return response;
        });
    }
}
