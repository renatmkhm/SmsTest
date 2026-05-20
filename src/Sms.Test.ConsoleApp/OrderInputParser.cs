using System.Globalization;
using DomainMenuItem = Sms.Test.Client.MenuItem;
using DomainOrderItem = Sms.Test.Client.OrderItem;

namespace Sms.Test.ConsoleApp;

public static class OrderInputParser
{
    public static OrderInputParseResult Parse(string? input, IReadOnlyDictionary<string, DomainMenuItem> menuByArticle)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return OrderInputParseResult.Fail("Введите хотя бы одну позицию заказа.");
        }

        var items = new List<DomainOrderItem>();
        var parts = input.Split(';', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return OrderInputParseResult.Fail("Введите позиции в формате Код:Количество;Код:Количество.");
        }

        foreach (var part in parts)
        {
            var pair = part.Split(':', StringSplitOptions.TrimEntries);
            if (pair.Length != 2 || string.IsNullOrWhiteSpace(pair[0]) || string.IsNullOrWhiteSpace(pair[1]))
            {
                return OrderInputParseResult.Fail($"Позиция \"{part}\" должна быть в формате Код:Количество.");
            }

            var article = pair[0];
            if (!menuByArticle.TryGetValue(article, out var menuItem))
            {
                return OrderInputParseResult.Fail($"Блюдо с кодом \"{article}\" не найдено.");
            }

            var normalizedQuantity = pair[1].Replace(',', '.');
            if (!decimal.TryParse(normalizedQuantity, NumberStyles.Number, CultureInfo.InvariantCulture, out var quantity) || quantity <= 0)
            {
                return OrderInputParseResult.Fail($"Количество для кода \"{article}\" должно быть больше нуля.");
            }

            items.Add(new DomainOrderItem(menuItem.Id, quantity));
        }

        return OrderInputParseResult.Ok(items);
    }
}
