namespace Sms.Test.Client;

public sealed record Order(string Id, IReadOnlyList<OrderItem> Items);
