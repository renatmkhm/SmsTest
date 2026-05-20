using System.IO;
using System.Text;

namespace Sms.Test.WpfApp;

public sealed class FileVariableChangeLogger : IVariableChangeLogger
{
    private readonly string _logDirectory;

    public FileVariableChangeLogger(string logDirectory)
    {
        _logDirectory = logDirectory;
    }

    public void LogChange(string name, string oldValue, string newValue)
    {
        Directory.CreateDirectory(_logDirectory);
        var logPath = Path.Combine(_logDirectory, $"test-sms-wpf-app-{DateTime.Now:yyyyMMdd}.log");
        var message = $"{DateTime.Now:O} {name}: \"{oldValue}\" -> \"{newValue}\"{Environment.NewLine}";
        File.AppendAllText(logPath, message, Encoding.UTF8);
    }
}
