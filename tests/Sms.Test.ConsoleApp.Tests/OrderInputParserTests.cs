using Sms.Test.Client;
using Sms.Test.ConsoleApp;
using DomainMenuItem = Sms.Test.Client.MenuItem;

namespace Sms.Test.ConsoleApp.Tests;

public sealed class OrderInputParserTests
{
    private static readonly IReadOnlyDictionary<string, DomainMenuItem> MenuByArticle =
        new Dictionary<string, DomainMenuItem>(StringComparer.OrdinalIgnoreCase)
        {
            ["A1004292"] = new("5979224", "A1004292", "Каша гречневая", 50m, false, "ПРОИЗВОДСТВО\\Гарниры", ["57890975627974236429"]),
            ["A1004293"] = new("9084246", "A1004293", "Конфеты Коровка", 300m, true, "ДЕСЕРТЫ\\Развес", [])
        };

    [Theory]
    [InlineData("A1004292:1;A1004293:0.408", 1, 0.408)]
    [InlineData("A1004292:1; A1004293:0,408", 1, 0.408)]
    public void Parse_accepts_semicolon_article_quantity_input_and_resolves_articles_to_ids(
        string input,
        decimal firstQuantity,
        decimal secondQuantity)
    {
        var result = OrderInputParser.Parse(input, MenuByArticle);

        Assert.True(result.Success);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("5979224", result.Items[0].Id);
        Assert.Equal(firstQuantity, result.Items[0].Quantity);
        Assert.Equal("9084246", result.Items[1].Id);
        Assert.Equal(secondQuantity, result.Items[1].Quantity);
    }

    [Theory]
    [InlineData("")]
    [InlineData("A1004292")]
    [InlineData("A1004292:0")]
    [InlineData("A1004292:-1")]
    [InlineData("UNKNOWN:1")]
    [InlineData("A1004292:abc")]
    public void Parse_rejects_invalid_input_with_message(string input)
    {
        var result = OrderInputParser.Parse(input, MenuByArticle);

        Assert.False(result.Success);
        Assert.NotEmpty(result.ErrorMessage);
        Assert.Empty(result.Items);
    }
}
