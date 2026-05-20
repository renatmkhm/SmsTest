using Microsoft.Extensions.Configuration;
using Sms.Test.Client;
using DomainMenuItem = Sms.Test.Client.MenuItem;
using DomainOrder = Sms.Test.Client.Order;
using DomainOrderItem = Sms.Test.Client.OrderItem;

namespace Sms.Test.ConsoleApp;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        using var transcript = ConsoleTranscript.Start(Path.Combine(AppContext.BaseDirectory, "Logs"));

        try
        {
            var settings = LoadSettings();

            await DatabaseInitializer.EnsureDatabaseAndTableAsync(
                settings.ConnectionStrings.MaintenanceDatabase,
                settings.ConnectionStrings.ApplicationDatabase,
                settings.Database.Name);

            var smsClient = SmsClientFactory.Create(settings.Sms);
            var menuResult = await smsClient.GetMenuAsync(withPrice: true);
            if (!menuResult.Success)
            {
                Console.WriteLine(menuResult.ErrorMessage);
                return 1;
            }

            var menuItems = menuResult.Value;
            var repository = new MenuRepository(settings.ConnectionStrings.ApplicationDatabase);
            await repository.UpsertMenuItemsAsync(menuItems);

            foreach (var item in menuItems)
            {
                Console.WriteLine($"{item.Name} – {item.Article} – {item.Price}");
            }

            var menuByArticle = menuItems.ToDictionary(item => item.Article, StringComparer.OrdinalIgnoreCase);
            var orderItems = ReadOrderItems(transcript, menuByArticle);
            var order = new DomainOrder(Guid.NewGuid().ToString("D").ToUpperInvariant(), orderItems);

            var sendResult = await smsClient.SendOrderAsync(order);
            Console.WriteLine(sendResult.Success ? "УСПЕХ" : sendResult.ErrorMessage);
            return sendResult.Success ? 0 : 1;
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception.Message);
            return 1;
        }
    }

    private static AppSettings LoadSettings()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        return configuration.Get<AppSettings>() ?? throw new InvalidOperationException("appsettings.json is empty.");
    }

    private static IReadOnlyList<DomainOrderItem> ReadOrderItems(ConsoleTranscript transcript, IReadOnlyDictionary<string, DomainMenuItem> menuByArticle)
    {
        while (true)
        {
            Console.WriteLine("Введите список блюд в формате Код1:Количество1;Код2:Количество2;...");
            var input = transcript.ReadLine();
            var parseResult = OrderInputParser.Parse(input, menuByArticle);
            if (parseResult.Success)
            {
                return parseResult.Items;
            }

            Console.WriteLine(parseResult.ErrorMessage);
        }
    }
}
