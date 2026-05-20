using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Sms.Test.WpfApp;

public sealed class EnvironmentVariablesViewModel
{
    private readonly EnvironmentVariableManager _manager;

    public EnvironmentVariablesViewModel(EnvironmentVariableManager manager, EnvironmentVariableSettings settings)
    {
        _manager = manager;
        Variables = manager.Load(settings);
        SaveVariableCommand = new RelayCommand<EnvironmentVariableItem>(_manager.Save);
    }

    public ObservableCollection<EnvironmentVariableItem> Variables { get; }

    public ICommand SaveVariableCommand { get; }
}
