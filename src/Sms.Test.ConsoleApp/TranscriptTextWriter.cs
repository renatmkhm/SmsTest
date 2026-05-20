using System.Text;

namespace Sms.Test.ConsoleApp;

public sealed class TranscriptTextWriter : TextWriter
{
    private readonly TextWriter _consoleWriter;
    private readonly StreamWriter _logWriter;

    public TranscriptTextWriter(TextWriter consoleWriter, string logFilePath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(logFilePath)!);
        _consoleWriter = consoleWriter;
        _logWriter = new StreamWriter(File.Open(logFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), Encoding.UTF8)
        {
            AutoFlush = true
        };
    }

    public override Encoding Encoding => _consoleWriter.Encoding;

    public override void Write(char value)
    {
        _consoleWriter.Write(value);
        _logWriter.Write(value);
    }

    public override void Write(string? value)
    {
        _consoleWriter.Write(value);
        _logWriter.Write(value);
    }

    public override void WriteLine(string? value)
    {
        _consoleWriter.WriteLine(value);
        _logWriter.WriteLine(value);
    }

    public void WriteInputLine(string? value)
    {
        _logWriter.WriteLine(value);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _logWriter.Dispose();
        }

        base.Dispose(disposing);
    }
}
