namespace Sms.Test.ConsoleApp;

public sealed class ConsoleTranscript : IDisposable
{
    private readonly TextWriter _originalOut;
    private readonly TextWriter _originalError;
    private readonly TranscriptTextWriter _writer;

    private ConsoleTranscript(TextWriter originalOut, TextWriter originalError, TranscriptTextWriter writer)
    {
        _originalOut = originalOut;
        _originalError = originalError;
        _writer = writer;
    }

    public static ConsoleTranscript Start(string logDirectory)
    {
        var logPath = Path.Combine(logDirectory, $"test-sms-console-app-{DateTime.Now:yyyyMMdd}.log");
        var originalOut = Console.Out;
        var originalError = Console.Error;
        var writer = new TranscriptTextWriter(originalOut, logPath);

        Console.SetOut(writer);
        Console.SetError(writer);

        return new ConsoleTranscript(originalOut, originalError, writer);
    }

    public string? ReadLine()
    {
        var line = Console.ReadLine();
        _writer.WriteInputLine(line);
        return line;
    }

    public void Dispose()
    {
        Console.SetOut(_originalOut);
        Console.SetError(_originalError);
        _writer.Dispose();
    }
}
