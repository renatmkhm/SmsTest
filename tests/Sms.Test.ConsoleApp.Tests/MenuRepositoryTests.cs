using Npgsql;
using Sms.Test.Client;
using Sms.Test.ConsoleApp;
using Testcontainers.PostgreSql;
using DomainMenuItem = Sms.Test.Client.MenuItem;

namespace Sms.Test.ConsoleApp.Tests;

public sealed class MenuRepositoryTests
{
    [Fact]
    public async Task EnsureDatabaseAndTableAsync_creates_database_table_and_upserts_menu_items()
    {
        if (!await DockerIsAvailableAsync())
        {
            return;
        }

        PostgreSqlContainer container;
        try
        {
            container = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .Build();
        }
        catch (ArgumentException)
        {
            return;
        }

        await using (container)
        {
        await container.StartAsync();

        var maintenanceBuilder = new NpgsqlConnectionStringBuilder(container.GetConnectionString())
        {
            Database = "postgres"
        };
        var databaseName = "sms_test_" + Guid.NewGuid().ToString("N")[..8];
        var applicationBuilder = new NpgsqlConnectionStringBuilder(container.GetConnectionString())
        {
            Database = databaseName
        };

        await DatabaseInitializer.EnsureDatabaseAndTableAsync(
            maintenanceBuilder.ConnectionString,
            applicationBuilder.ConnectionString,
            databaseName);

        var repository = new MenuRepository(applicationBuilder.ConnectionString);
        await repository.UpsertMenuItemsAsync(
        [
            new DomainMenuItem("5979224", "A1004292", "Каша гречневая", 50m, false, "ПРОИЗВОДСТВО\\Гарниры", ["57890975627974236429"]),
            new DomainMenuItem("9084246", "A1004293", "Конфеты Коровка", 300m, true, "ДЕСЕРТЫ\\Развес", [])
        ]);

        await using var connection = new NpgsqlConnection(applicationBuilder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("select count(*) from menu_items", connection);
        var count = (long)(await command.ExecuteScalarAsync())!;

        Assert.Equal(2, count);
        }
    }

    private static async Task<bool> DockerIsAvailableAsync()
    {
        try
        {
            using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "info --format {{.ServerVersion}}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });

            if (process is null)
            {
                return false;
            }

            await process.WaitForExitAsync();
            return process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}
