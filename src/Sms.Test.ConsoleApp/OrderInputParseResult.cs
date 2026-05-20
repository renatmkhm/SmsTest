using DomainOrderItem = Sms.Test.Client.OrderItem;

namespace Sms.Test.ConsoleApp;

public sealed record OrderInputParseResult(bool Success, IReadOnlyList<DomainOrderItem> Items, string ErrorMessage)
{
    public static OrderInputParseResult Ok(IReadOnlyList<DomainOrderItem> items) => new(true, items, string.Empty);

    public static OrderInputParseResult Fail(string errorMessage) => new(false, [], errorMessage);
}
