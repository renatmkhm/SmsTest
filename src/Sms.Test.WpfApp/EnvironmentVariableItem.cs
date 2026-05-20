using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Sms.Test.WpfApp;

public sealed class EnvironmentVariableItem : INotifyPropertyChanged
{
    private string _value;

    public EnvironmentVariableItem(string name, string value, string comment)
    {
        Name = name;
        _value = value;
        OriginalValue = value;
        Comment = comment;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; }

    public string Value
    {
        get => _value;
        set
        {
            if (_value == value)
            {
                return;
            }

            _value = value;
            OnPropertyChanged();
        }
    }

    public string Comment { get; }

    public string OriginalValue { get; set; }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
