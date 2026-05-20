using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Sms.Test.Client;
using DomainOrder = Sms.Test.Client.Order;
using DomainOrderItem = Sms.Test.Client.OrderItem;
using GrpcMenuItem = Sms.Test.MenuItem;
using GrpcOrder = Sms.Test.Order;
using GrpcService = Sms.Test.SmsTestService;

namespace Sms.Test.Client.Tests;

public sealed class GrpcSmsClientTests
{
    [Fact]
    public async Task GetMenuAsync_maps_grpc_success_response_to_domain_menu_items()
    {
        using var server = CreateGrpcServer(new TestGrpcService());
        using var channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions
        {
            HttpHandler = server.CreateHandler()
        });
        var client = new GrpcSmsClient(channel);

        var result = await client.GetMenuAsync(withPrice: true);

        Assert.True(result.Success);
        var item = Assert.Single(result.Value);
        Assert.Equal("5979224", item.Id);
        Assert.Equal("A1004292", item.Article);
        Assert.Equal("Каша гречневая", item.Name);
        Assert.Equal(50m, item.Price);
        Assert.False(item.IsWeighted);
        Assert.Equal("ПРОИЗВОДСТВО\\Гарниры", item.FullPath);
        Assert.Equal("57890975627974236429", Assert.Single(item.Barcodes));
    }

    [Fact]
    public async Task SendOrderAsync_maps_grpc_error_response_to_domain_error()
    {
        using var server = CreateGrpcServer(new TestGrpcService(sendOrderSuccess: false));
        using var channel = GrpcChannel.ForAddress("http://localhost", new GrpcChannelOptions
        {
            HttpHandler = server.CreateHandler()
        });
        var client = new GrpcSmsClient(channel);

        var result = await client.SendOrderAsync(new DomainOrder("order-1", [new DomainOrderItem("5979224", 2m)]));

        Assert.False(result.Success);
        Assert.Equal("Заказ отклонен", result.ErrorMessage);
    }

    private static TestServer CreateGrpcServer(TestGrpcService service)
    {
        var builder = new WebHostBuilder()
            .ConfigureServices(services =>
            {
                services.AddGrpc();
                services.AddSingleton(service);
            })
            .Configure(app =>
            {
                app.UseRouting();
                app.UseEndpoints(endpoints => endpoints.MapGrpcService<TestGrpcService>());
            });

        return new TestServer(builder);
    }

    private sealed class TestGrpcService(bool sendOrderSuccess = true) : GrpcService.SmsTestServiceBase
    {
        public override Task<GetMenuResponse> GetMenu(BoolValue request, ServerCallContext context)
        {
            var response = new GetMenuResponse
            {
                Success = true,
                ErrorMessage = ""
            };
            response.MenuItems.Add(new GrpcMenuItem
            {
                Id = "5979224",
                Article = "A1004292",
                Name = "Каша гречневая",
                Price = 50,
                IsWeighted = false,
                FullPath = "ПРОИЗВОДСТВО\\Гарниры",
                Barcodes = { "57890975627974236429" }
            });

            return Task.FromResult(response);
        }

        public override Task<SendOrderResponse> SendOrder(GrpcOrder request, ServerCallContext context)
        {
            return Task.FromResult(new SendOrderResponse
            {
                Success = sendOrderSuccess,
                ErrorMessage = sendOrderSuccess ? "" : "Заказ отклонен"
            });
        }
    }
}
