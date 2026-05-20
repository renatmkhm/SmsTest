namespace Sms.Test.WpfApp;

public interface IVariableChangeLogger
{
    void LogChange(string name, string oldValue, string newValue);
}
