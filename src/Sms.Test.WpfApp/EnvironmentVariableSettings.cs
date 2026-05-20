namespace Sms.Test.WpfApp;

public sealed class EnvironmentVariableSettings
{
    public string[] EnvironmentVariables { get; init; } = [];

    public Dictionary<string, string> EnvironmentVariableDefaults { get; init; } = new(StringComparer.OrdinalIgnoreCase);

    public Dictionary<string, string> EnvironmentVariableComments { get; init; } = new(StringComparer.OrdinalIgnoreCase);
}
