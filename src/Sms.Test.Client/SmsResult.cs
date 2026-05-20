namespace Sms.Test.Client;

public sealed record SmsResult(bool Success, string ErrorMessage)
{
    public static SmsResult Ok() => new(true, string.Empty);

    public static SmsResult Fail(string errorMessage) => new(false, errorMessage);
}

public sealed record SmsResult<T>(bool Success, string ErrorMessage, T Value)
{
    public static SmsResult<T> Ok(T value) => new(true, string.Empty, value);

    public static SmsResult<T> Fail(string errorMessage, T emptyValue) => new(false, errorMessage, emptyValue);
}
