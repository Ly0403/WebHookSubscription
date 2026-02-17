using WebHookSubscription.Presentation.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation().AddInfrastructure().AddApplication();

var app = builder.Build();

app.MapPresentation();

app.Run();