using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sms.Test.Client;

public sealed class HttpSmsClient : ISmsClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _httpClient;
    private readonly HttpSmsClientOptions _options;

    public HttpSmsClient(HttpClient httpClient, HttpSmsClientOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<SmsResult<IReadOnlyList<MenuItem>>> GetMenuAsync(bool withPrice = true, CancellationToken cancellationToken = default)
    {
        var request = new
        {
            Command = "GetMenu",
            CommandParameters = new
            {
                WithPrice = withPrice
            }
        };

        var response = await PostAsync<HttpEnvelope<GetMenuData>>(request, cancellationToken);
        if (!response.Success)
        {
            return SmsResult<IReadOnlyList<MenuItem>>.Fail(response.ErrorMessage, []);
        }

        var menuItems = response.Data?.MenuItems?
            .Select(item => new MenuItem(
                item.Id ?? string.Empty,
                item.Article ?? string.Empty,
                item.Name ?? string.Empty,
                item.Price,
                item.IsWeighted,
                item.FullPath ?? string.Empty,
                item.Barcodes ?? []))
            .ToArray() ?? [];

        return SmsResult<IReadOnlyList<MenuItem>>.Ok(menuItems);
    }

    public async Task<SmsResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default)
    {
        var request = new
        {
            Command = "SendOrder",
            CommandParameters = new
            {
                OrderId = order.Id,
                MenuItems = order.Items.Select(item => new
                {
                    item.Id,
                    Quantity = FormatDecimal(item.Quantity)
                })
            }
        };

        var response = await PostAsync<HttpEnvelope<object>>(request, cancellationToken);
        return response.Success
            ? SmsResult.Ok()
            : SmsResult.Fail(response.ErrorMessage);
    }

    private async Task<TEnvelope> PostAsync<TEnvelope>(object request, CancellationToken cancellationToken)
        where TEnvelope : HttpEnvelopeBase
    {
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, _options.Endpoint)
        {
            Content = new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8, "application/json")
        };
        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", CreateBasicToken());

        using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var envelope = JsonSerializer.Deserialize<TEnvelope>(content, JsonOptions);
        if (envelope is null)
        {
            throw new InvalidOperationException("Server response is empty or has invalid JSON.");
        }

        return envelope;
    }

    private string CreateBasicToken()
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_options.Username}:{_options.Password}"));
    }

    private static string FormatDecimal(decimal value)
    {
        return value.ToString("0.#############################", CultureInfo.InvariantCulture);
    }

    private abstract class HttpEnvelopeBase
    {
        public bool Success { get; init; }

        public string ErrorMessage { get; init; } = string.Empty;
    }

    private sealed class HttpEnvelope<TData> : HttpEnvelopeBase
    {
        public string Command { get; init; } = string.Empty;

        public TData? Data { get; init; }
    }

    private sealed class GetMenuData
    {
        public MenuItemDto[] MenuItems { get; init; } = [];
    }

    private sealed class MenuItemDto
    {
        public string? Id { get; init; }

        public string? Article { get; init; }

        public string? Name { get; init; }

        public decimal Price { get; init; }

        public bool IsWeighted { get; init; }

        public string? FullPath { get; init; }

        public string[] Barcodes { get; init; } = [];
    }
}
