namespace Sms.Test.ConsoleApp;

public sealed class AppSettings
{
    public SmsSettings Sms { get; init; } = new();

    public DatabaseSettings Database { get; init; } = new();

    public ConnectionStrings ConnectionStrings { get; init; } = new();
}

public sealed class SmsSettings
{
    public string Transport { get; init; } = "Grpc";

    public HttpSmsSettings Http { get; init; } = new();

    public GrpcSmsSettings Grpc { get; init; } = new();
}

public sealed class HttpSmsSettings
{
    public string Endpoint { get; init; } = string.Empty;

    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;
}

public sealed class GrpcSmsSettings
{
    public string Address { get; init; } = string.Empty;
}

public sealed class DatabaseSettings
{
    public string Name { get; init; } = "sms_test";
}

public sealed class ConnectionStrings
{
    public string MaintenanceDatabase { get; init; } = string.Empty;

    public string ApplicationDatabase { get; init; } = string.Empty;
}
