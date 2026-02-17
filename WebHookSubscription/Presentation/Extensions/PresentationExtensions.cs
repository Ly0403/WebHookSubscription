using Carter;
using Microsoft.Data.Sqlite;
using System.Data;
using WebHookSubscription.Infrastructure.Database;

namespace WebHookSubscription.Presentation.Extensions;

public static class PresentationExtensions
{
    public const string ConnectionString = "DataSource=webhook.db";
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddCarter();
        services.AddSingleton<IDbConnection>(_ =>
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        });
        return services;
    }
    public static WebApplication MapPresentation(this WebApplication app)
    {
        app.MapCarter();

        using var scope = app.Services.CreateScope();
        var connection = scope.ServiceProvider.GetRequiredService<IDbConnection>();
        InitialDatabase.SeedData(connection);

        return app;
    }
}

