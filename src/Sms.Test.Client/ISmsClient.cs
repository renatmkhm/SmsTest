namespace Sms.Test.Client;

public interface ISmsClient
{
    Task<SmsResult<IReadOnlyList<MenuItem>>> GetMenuAsync(bool withPrice = true, CancellationToken cancellationToken = default);

    Task<SmsResult> SendOrderAsync(Order order, CancellationToken cancellationToken = default);
}
