using Sms.Test.WpfApp;

namespace Sms.Test.WpfApp.Tests;

public sealed class EnvironmentVariableManagerTests
{
    [Fact]
    public void Load_initializes_missing_variables_with_defaults_and_comments()
    {
        var store = new InMemoryEnvironmentVariableStore();
        var logger = new InMemoryVariableChangeLogger();
        var manager = new EnvironmentVariableManager(store, logger);
        var settings = new EnvironmentVariableSettings
        {
            EnvironmentVariables = ["SMS_ENDPOINT", "SMS_TOKEN"],
            EnvironmentVariableDefaults = new Dictionary<string, string>
            {
                ["SMS_ENDPOINT"] = "https://sms.example/api"
            },
            EnvironmentVariableComments = new Dictionary<string, string>
            {
                ["SMS_ENDPOINT"] = "Адрес сервера",
                ["SMS_TOKEN"] = "Токен доступа"
            }
        };

        var items = manager.Load(settings);

        Assert.Equal(2, items.Count);
        Assert.Equal("https://sms.example/api", store.Values["SMS_ENDPOINT"]);
        Assert.Equal("", store.Values["SMS_TOKEN"]);
        Assert.Equal("Адрес сервера", items[0].Comment);
        Assert.Equal("Токен доступа", items[1].Comment);
    }

    [Fact]
    public void Save_updates_user_scope_store_current_process_and_writes_change_log()
    {
        var store = new InMemoryEnvironmentVariableStore();
        var logger = new InMemoryVariableChangeLogger();
        var manager = new EnvironmentVariableManager(store, logger);
        var item = new EnvironmentVariableItem("SMS_TOKEN", "old", "Токен доступа")
        {
            Value = "new"
        };

        manager.Save(item);

        Assert.Equal("new", store.Values["SMS_TOKEN"]);
        Assert.Equal(("SMS_TOKEN", "old", "new"), Assert.Single(logger.Entries));
        Assert.Equal("new", item.OriginalValue);
    }

    [Fact]
    public void Load_uses_comments_as_ui_metadata_without_creating_comment_variables()
    {
        var store = new InMemoryEnvironmentVariableStore();
        var manager = new EnvironmentVariableManager(store, new InMemoryVariableChangeLogger());

        manager.Load(new EnvironmentVariableSettings
        {
            EnvironmentVariables = ["SMS_ENDPOINT"],
            EnvironmentVariableComments = new Dictionary<string, string>
            {
                ["SMS_ENDPOINT"] = "Адрес сервера"
            }
        });

        Assert.DoesNotContain("Адрес сервера", store.Values.Keys);
        Assert.DoesNotContain("SMS_ENDPOINT_COMMENT", store.Values.Keys);
    }

    private sealed class InMemoryEnvironmentVariableStore : IEnvironmentVariableStore
    {
        public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);

        public string? Get(string name)
        {
            return Values.TryGetValue(name, out var value) ? value : null;
        }

        public void Set(string name, string value)
        {
            Values[name] = value;
        }
    }

    private sealed class InMemoryVariableChangeLogger : IVariableChangeLogger
    {
        public List<(string Name, string OldValue, string NewValue)> Entries { get; } = [];

        public void LogChange(string name, string oldValue, string newValue)
        {
            Entries.Add((name, oldValue, newValue));
        }
    }
}
