using Sms.Test.Client;

namespace Sms.Test.ConsoleApp;

public static class SmsClientFactory
{
    public static ISmsClient Create(SmsSettings settings)
    {
        if (settings.Transport.Equals("Http", StringComparison.OrdinalIgnoreCase))
        {
            if (!Uri.TryCreate(settings.Http.Endpoint, UriKind.Absolute, out var endpoint))
            {
                throw new InvalidOperationException("Sms:Http:Endpoint must contain an absolute URI.");
            }

            return new HttpSmsClient(new HttpClient(), new HttpSmsClientOptions
            {
                Endpoint = endpoint,
                Username = settings.Http.Username,
                Password = settings.Http.Password
            });
        }

        if (string.IsNullOrWhiteSpace(settings.Grpc.Address))
        {
            throw new InvalidOperationException("Sms:Grpc:Address must be configured for gRPC transport.");
        }

        return new GrpcSmsClient(settings.Grpc.Address);
    }
}
