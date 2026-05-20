using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Sms.Test.Client;

namespace Sms.Test.Client.Tests;

public sealed class HttpSmsClientTests
{
    [Fact]
    public async Task GetMenuAsync_sends_basic_auth_get_menu_request_and_maps_success_response()
    {
        using var handler = new CapturingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
            {
              "Command": "GetMenu",
              "Success": true,
              "ErrorMessage": "",
              "Data": {
                "MenuItems": [
                  {
                    "Id": "5979224",
                    "Article": "A1004292",
                    "Name": "Каша гречневая",
                    "Price": 50,
                    "IsWeighted": false,
                    "FullPath": "ПРОИЗВОДСТВО\\Гарниры",
                    "Barcodes": ["57890975627974236429"]
                  }
                ]
              }
            }
            """, Encoding.UTF8, "application/json")
        });
        using var httpClient = new HttpClient(handler);
        var client = new HttpSmsClient(httpClient, new HttpSmsClientOptions
        {
            Endpoint = new Uri("https://sms.example/api"),
            Username = "demo",
            Password = "secret"
        });

        var result = await client.GetMenuAsync(withPrice: true);

        Assert.True(result.Success);
        var menuItem = Assert.Single(result.Value);
        Assert.Equal("5979224", menuItem.Id);
        Assert.Equal("A1004292", menuItem.Article);
        Assert.Equal("Каша гречневая", menuItem.Name);
        Assert.Equal(50m, menuItem.Price);
        Assert.False(menuItem.IsWeighted);
        Assert.Equal("ПРОИЗВОДСТВО\\Гарниры", menuItem.FullPath);
        Assert.Equal("57890975627974236429", Assert.Single(menuItem.Barcodes));

        Assert.Equal(HttpMethod.Post, handler.LastRequest!.Method);
        Assert.Equal("https://sms.example/api", handler.LastRequest.RequestUri!.ToString());
        Assert.Equal("Basic", handler.LastRequest.Headers.Authorization!.Scheme);
        Assert.Equal(Convert.ToBase64String(Encoding.UTF8.GetBytes("demo:secret")), handler.LastRequest.Headers.Authorization.Parameter);

        using var document = JsonDocument.Parse(handler.LastBody);
        Assert.Equal("GetMenu", document.RootElement.GetProperty("Command").GetString());
        Assert.True(document.RootElement.GetProperty("CommandParameters").GetProperty("WithPrice").GetBoolean());
    }

    [Fact]
    public async Task GetMenuAsync_returns_error_message_when_success_is_false()
    {
        using var handler = new CapturingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
            {
              "Command": "GetMenu",
              "Success": false,
              "ErrorMessage": "Некорректный запрос"
            }
            """, Encoding.UTF8, "application/json")
        });
        using var httpClient = new HttpClient(handler);
        var client = new HttpSmsClient(httpClient, new HttpSmsClientOptions
        {
            Endpoint = new Uri("https://sms.example/api"),
            Username = "demo",
            Password = "secret"
        });

        var result = await client.GetMenuAsync();

        Assert.False(result.Success);
        Assert.Equal("Некорректный запрос", result.ErrorMessage);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task SendOrderAsync_sends_order_request_with_string_quantities_and_maps_success()
    {
        using var handler = new CapturingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""
            {
              "Command": "SendOrder",
              "Success": true,
              "ErrorMessage": ""
            }
            """, Encoding.UTF8, "application/json")
        });
        using var httpClient = new HttpClient(handler);
        var client = new HttpSmsClient(httpClient, new HttpSmsClientOptions
        {
            Endpoint = new Uri("https://sms.example/api"),
            Username = "demo",
            Password = "secret"
        });
        var order = new Order("62137983-1117-4D10-87C1-EF40A4348250",
        [
            new OrderItem("5979224", 1m),
            new OrderItem("9084246", 0.408m)
        ]);

        var result = await client.SendOrderAsync(order);

        Assert.True(result.Success);
        using var document = JsonDocument.Parse(handler.LastBody);
        var parameters = document.RootElement.GetProperty("CommandParameters");
        Assert.Equal("SendOrder", document.RootElement.GetProperty("Command").GetString());
        Assert.Equal(order.Id, parameters.GetProperty("OrderId").GetString());
        var items = parameters.GetProperty("MenuItems").EnumerateArray().ToArray();
        Assert.Equal("5979224", items[0].GetProperty("Id").GetString());
        Assert.Equal("1", items[0].GetProperty("Quantity").GetString());
        Assert.Equal("9084246", items[1].GetProperty("Id").GetString());
        Assert.Equal("0.408", items[1].GetProperty("Quantity").GetString());
    }

    private sealed class CapturingHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public HttpRequestMessage? LastRequest { get; private set; }
        public string LastBody { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequest = request;
            LastBody = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            return responseFactory(request);
        }
    }
}
