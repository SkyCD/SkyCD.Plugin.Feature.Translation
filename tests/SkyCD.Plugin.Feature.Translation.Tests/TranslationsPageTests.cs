using System.Globalization;
using SkyCD.Plugin.Feature.Translation.Configuration;
using SkyCD.Translation.Contracts;
using SkyCD.UI.Localization;
using Xunit;

namespace SkyCD.Plugin.Feature.Translation.Tests;

public sealed class TranslationsPageTests
{
    [Fact]
    public void TranslationsPage_ProvidesSettingsTextForBothApplicationLanguages()
    {
        var service = new LocalizationService();
        service.Register("plugins." + ITranslator.ProviderId, new TranslationsPage());

        var english = CultureInfo.GetCultureInfo("en");
        var lithuanian = CultureInfo.GetCultureInfo("lt-LT");
        Assert.Equal("Translations", service.Get(TranslationSettingsText.Title, english));
        Assert.Equal("Vertimai", service.Get(TranslationSettingsText.Title, lithuanian));
        Assert.Equal("Teikėjas", service.Get(TranslationSettingsText.Provider, lithuanian));
        Assert.Equal("API raktas", service.Get(TranslationSettingsText.ApiKey, lithuanian));
        Assert.Equal("Regionas", service.Get(TranslationSettingsText.Region, lithuanian));
        foreach (var backend in TranslationBackend.All)
        {
            var key = Assert.IsType<string>(backend.SetupKey);
            Assert.NotEqual(key, service.Get(key, english));
            Assert.NotEqual(service.Get(key, english), service.Get(key, lithuanian));
        }
    }
}
