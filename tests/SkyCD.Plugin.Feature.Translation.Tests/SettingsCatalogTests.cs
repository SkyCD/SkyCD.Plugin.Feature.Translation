using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SkyCD.Plugin.Feature.Translation.Configuration;
using Xunit;
using YamlDotNet.Serialization;

namespace SkyCD.Plugin.Feature.Translation.Tests;

public sealed class SettingsCatalogTests
{
    [Fact]
    public void SupportedCulturesAreEnglishAndLithuanian()
    {
        Assert.Equivalent(new[] { "en", "lt" }, new TranslationsPage().GetSupportedCultures());
    }

    [Fact]
    public void CatalogServesOnlyTheRequestedLanguage()
    {
        var page = new TranslationsPage();

        Assert.Contains("API key", page.GetCatalog("en"));
        Assert.DoesNotContain("API raktas", page.GetCatalog("en"));
        Assert.Contains("API raktas", page.GetCatalog("lt"));
    }

    [Fact]
    public void UnknownCultureReturnsNullSoTheHostFallsBackToEnglish()
    {
        Assert.Null(new TranslationsPage().GetCatalog("fr"));
    }

    [Fact]
    public void BlankCultureIsRejected()
    {
        Assert.Throws<ArgumentException>(() => new TranslationsPage().GetCatalog(" "));
    }

    [Fact]
    public void CatalogsMatchTheEmbeddedDocuments()
    {
        var page = new TranslationsPage();
        var catalogs = page.GetTranslations();

        Assert.Equivalent(new[] { "en", "lt" }, catalogs.Keys);
        Assert.Equal(page.GetCatalog("en"), catalogs["en"]);
        Assert.Equal(page.GetCatalog("lt"), catalogs["lt"]);
    }

    [Fact]
    public void CatalogsParseToIdenticalFlatKeySets()
    {
        var page = new TranslationsPage();
        var english = Parse(page.GetCatalog("en")!);
        var lithuanian = Parse(page.GetCatalog("lt")!);

        Assert.Equivalent(english.Keys, lithuanian.Keys);
        Assert.All(english.Values, value => Assert.NotNull(value));
    }

    [Fact]
    public void EnglishCatalogCoversEverySettingsKey()
    {
        var english = Parse(new TranslationsPage().GetCatalog("en")!);
        const string scope = "plugins.skycd.translation.ui.";
        var fields = typeof(TranslationSettingsText).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!);

        Assert.NotEmpty(fields);
        foreach (var key in fields)
        {
            Assert.StartsWith(scope, key);
            Assert.True(english.ContainsKey(key[scope.Length..]), $"Missing key: {key}");
        }
    }

    private static Dictionary<string, string?> Parse(string yaml) =>
        new DeserializerBuilder().WithDuplicateKeyChecking().Build()
            .Deserialize<Dictionary<string, string?>>(yaml);
}
