using System.Collections.ObjectModel;

namespace Sms.Test.WpfApp;

public sealed class EnvironmentVariableManager(IEnvironmentVariableStore store, IVariableChangeLogger logger)
{
    public ObservableCollection<EnvironmentVariableItem> Load(EnvironmentVariableSettings settings)
    {
        var items = new ObservableCollection<EnvironmentVariableItem>();
        foreach (var name in settings.EnvironmentVariables.Where(name => !string.IsNullOrWhiteSpace(name)))
        {
            var value = store.Get(name);
            if (value is null)
            {
                value = settings.EnvironmentVariableDefaults.TryGetValue(name, out var defaultValue)
                    ? defaultValue
                    : string.Empty;
                store.Set(name, value);
                logger.LogChange(name, string.Empty, value);
            }

            var comment = settings.EnvironmentVariableComments.TryGetValue(name, out var configuredComment)
                ? configuredComment
                : string.Empty;
            items.Add(new EnvironmentVariableItem(name, value, comment));
        }

        return items;
    }

    public void Save(EnvironmentVariableItem item)
    {
        if (item.Value == item.OriginalValue)
        {
            return;
        }

        var oldValue = item.OriginalValue;
        store.Set(item.Name, item.Value);
        logger.LogChange(item.Name, oldValue, item.Value);
        item.OriginalValue = item.Value;
    }
}
