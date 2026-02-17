using Dapper;
using System.Data;

namespace WebHookSubscription.Infrastructure.Database;

public static class InitialDatabase
{
    public static void SeedData(IDbConnection connection)
    {
        var sql = @"
            
            CREATE TABLE IF NOT EXISTS users(
            id TEXT PRIMARY KEY,
            name TEXT NOT NULL);

            CREATE TABLE IF NOT EXISTS webhooks(
            id TEXT PRIMARY KEY,
            url TEXT NOT NULL,
            completed_at TEXT,
            type TEXT NOT NULL);

            ";

        connection.Execute(sql);
    }
}
