using Npgsql;
using DomainMenuItem = Sms.Test.Client.MenuItem;

namespace Sms.Test.ConsoleApp;

public sealed class MenuRepository(string connectionString)
{
    public async Task UpsertMenuItemsAsync(IReadOnlyList<DomainMenuItem> menuItems, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var item in menuItems)
        {
            const string sql = """
                insert into menu_items (id, article, name, price, is_weighted, full_path, barcodes)
                values (@id, @article, @name, @price, @is_weighted, @full_path, @barcodes)
                on conflict (id) do update set
                    article = excluded.article,
                    name = excluded.name,
                    price = excluded.price,
                    is_weighted = excluded.is_weighted,
                    full_path = excluded.full_path,
                    barcodes = excluded.barcodes;
                """;

            await using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("id", item.Id);
            command.Parameters.AddWithValue("article", item.Article);
            command.Parameters.AddWithValue("name", item.Name);
            command.Parameters.AddWithValue("price", item.Price);
            command.Parameters.AddWithValue("is_weighted", item.IsWeighted);
            command.Parameters.AddWithValue("full_path", item.FullPath);
            command.Parameters.AddWithValue("barcodes", item.Barcodes.ToArray());

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
