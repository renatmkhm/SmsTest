using System.Windows;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace Sms.Test.WpfApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();
        var settings = configuration.Get<EnvironmentVariableSettings>()
            ?? throw new InvalidOperationException("appsettings.json is empty.");

        var manager = new EnvironmentVariableManager(
            new UserEnvironmentVariableStore(),
            new FileVariableChangeLogger(Path.Combine(AppContext.BaseDirectory, "Logs")));
        var viewModel = new EnvironmentVariablesViewModel(manager, settings);

        var window = new MainWindow
        {
            DataContext = viewModel
        };
        window.Show();
    }
}
