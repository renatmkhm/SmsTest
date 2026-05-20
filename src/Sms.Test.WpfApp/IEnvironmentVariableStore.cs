namespace Sms.Test.WpfApp;

public interface IEnvironmentVariableStore
{
    string? Get(string name);

    void Set(string name, string value);
}
