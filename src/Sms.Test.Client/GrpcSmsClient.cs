using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using GrpcOrder = Sms.Test.Order;
using GrpcOrderItem = Sms.Test.OrderItem;
using GrpcService = Sms.Test.SmsTestService;

namespace Sms.Test.Client;

public sealed class GrpcSmsClient : ISmsClient
{
    private readonly GrpcService.SmsTestServiceClient _client;

    public GrpcSmsClient(string address)
        : this(GrpcChannel.ForAddress(address))
    {
    }

    public GrpcSmsClient(GrpcChannel channel)
        : this(new GrpcService.SmsTestServiceClient(channel))
    {
    }

    public GrpcSmsClient(GrpcService.SmsTestServiceClient client)
    {
        _client = client;
    }

    public async Task<SmsResult<IReadOnlyList<MenuItem>>> GetMenuAsync(bool withPrice = true, CancellationToken cancellationToken = default)
    {
        var response = await _client.GetMenuAsync(new BoolValue { Value = withPrice }, cancellationToken: cancellationToken);
        if (!response.Success)
        {
            return SmsResult<IReadOnlyList<MenuItem>>.Fail(response.ErrorMessage, []);
        }

        var items = response.MenuItems
            .Select(item => new MenuItem(
                item.Id,
                item.Article,
                item.Name,
                Convert.ToDecimal(item.Price),
                item.IsWeighted,
                item.FullPath,
                item.Barcodes.ToArray()))
            .ToArray();

        return SmsResult<IReadOnlyList<MenuItem>>.Ok(items);
    }

    public async Task<SmsResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        var grpcOrder = new GrpcOrder
        {
            Id = order.Id
        };
        grpcOrder.OrderItems.AddRange(order.Items.Select(item => new GrpcOrderItem
        {
            Id = item.Id,
            Quantity = Convert.ToDouble(item.Quantity)
        }));

        var response = await _client.SendOrderAsync(grpcOrder, cancellationToken: cancellationToken);
        return response.Success
            ? SmsResult.Ok()
            : SmsResult.Fail(response.ErrorMessage);
    }
}
