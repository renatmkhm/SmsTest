using Npgsql;

namespace Sms.Test.ConsoleApp;

public static class DatabaseInitializer
{
    public static async Task EnsureDatabaseAndTableAsync(
        string maintenanceConnectionString,
        string applicationConnectionString,
        string databaseName,
        CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseAsync(maintenanceConnectionString, databaseName, cancellationToken);
        await EnsureTableAsync(applicationConnectionString, cancellationToken);
    }

    private static async Task EnsureDatabaseAsync(string connectionString, string databaseName, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var existsCommand = new NpgsqlCommand("select 1 from pg_database where datname = @name", connection);
        existsCommand.Parameters.AddWithValue("name", databaseName);
        var exists = await existsCommand.ExecuteScalarAsync(cancellationToken) is not null;
        if (exists)
        {
            return;
        }

        await using var createCommand = new NpgsqlCommand($"create database {QuoteIdentifier(databaseName)}", connection);
        await createCommand.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task EnsureTableAsync(string connectionString, CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        const string sql = """
            create table if not exists menu_items (
                id text primary key,
                article text not null unique,
                name text not null,
                price numeric(18, 3) not null,
                is_weighted boolean not null,
                full_path text not null,
                barcodes text[] not null
            );
            """;
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static string QuoteIdentifier(string identifier)
    {
        return "\"" + identifier.Replace("\"", "\"\"") + "\"";
    }
}
