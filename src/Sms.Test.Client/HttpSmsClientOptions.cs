namespace Sms.Test.Client;

public sealed class HttpSmsClientOptions
{
    public Uri Endpoint { get; init; } = null!;

    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}
