using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using SkyCD.Plugin.Feature.Translation.Contracts;
using SkyCD.Plugin.Feature.Translation.Exceptions;

namespace SkyCD.Plugin.Feature.Translation.Configuration;

internal static class TranslationSettingsText
{
    private const string Prefix = "plugins." + ITranslator.ProviderId + ".ui.";

    public const string Title = Prefix + "Title";
    public const string Provider = Prefix + "Provider";
    public const string ApiKey = Prefix + "ApiKey";
    public const string Region = Prefix + "Region";
    public const string GoogleSetup = Prefix + "GoogleSetup";
    public const string GoogleSetupLink = Prefix + "GoogleSetupLink";
    public const string GoogleWebSetup = Prefix + "GoogleWebSetup";
    public const string DeepLFreeSetup = Prefix + "DeepLFreeSetup";
    public const string DeepLProSetup = Prefix + "DeepLProSetup";
    public const string DeepLSetupLink = Prefix + "DeepLSetupLink";
    public const string AzureSetup = Prefix + "AzureSetup";
    public const string AzureSetupLink = Prefix + "AzureSetupLink";
    public const string UnavailableAi = Prefix + "UnavailableAi";
    public const string UnavailableAiSetup = Prefix + "UnavailableAiSetup";
    public const string AiBackendSetup = Prefix + "AiBackendSetup";

    public const string TestProvider = Prefix + "TestProvider";
    public const string TestUsage = Prefix + "TestUsage";
    public const string TestRunning = Prefix + "TestRunning";
    public const string TestResultTitle = Prefix + "TestResultTitle";
    public const string TestSucceeded = Prefix + "TestSucceeded";
    public const string TestMissingKey = Prefix + "TestMissingKey";
    public const string TestRejected = Prefix + "TestRejected";
    public const string TestQuota = Prefix + "TestQuota";
    public const string TestNetwork = Prefix + "TestNetwork";
    public const string TestTimeout = Prefix + "TestTimeout";
    public const string TestUnavailable = Prefix + "TestUnavailable";
    public const string TestFailed = Prefix + "TestFailed";
    public const string TestAgentStart = Prefix + "TestAgentStart";
    public const string TestAuthenticationRequired = Prefix + "TestAuthenticationRequired";
    public const string TestEmptyResult = Prefix + "TestEmptyResult";

    private const string ResourcePrefix = "SkyCD.Plugin.Feature.Translation.Configuration.";

    public static IReadOnlySet<string> GetSupportedCultures() =>
        new SortedSet<string>(AvailableCultures().Keys, StringComparer.OrdinalIgnoreCase);

    public static string? GetCatalog(string cultureName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cultureName);
        var wanted = CultureInfo.GetCultureInfo(cultureName.Trim()).Name;
        return AvailableCultures().TryGetValue(wanted, out var resourceName)
            ? ReadCatalog(wanted, resourceName)
            : null;
    }

    public static IReadOnlyDictionary<string, string> Catalogs
    {
        get
        {
            var catalogs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var culture in AvailableCultures().Keys)
            {
                catalogs[culture] = GetCatalog(culture)
                    ?? throw new TranslationLocalizationException($"embedded catalog '{culture}' is missing");
            }

            return catalogs;
        }
    }

    private static SortedDictionary<string, string> AvailableCultures()
    {
        var cultures = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in typeof(TranslationSettingsText).Assembly.GetManifestResourceNames())
        {
            if (!name.StartsWith(ResourcePrefix, StringComparison.Ordinal)
                || !name.EndsWith(".yaml", StringComparison.Ordinal))
            {
                continue;
            }

            // The final dash separates the culture (including an optional region) from the catalog group.
            var fileName = name[ResourcePrefix.Length..^".yaml".Length];
            var separator = fileName.LastIndexOf('-');
            var candidate = separator < 0 ? fileName : fileName[..separator];
            try
            {
                cultures[CultureInfo.GetCultureInfo(candidate).Name] = name;
            }
            catch (CultureNotFoundException)
            {
                // Not a culture catalog; leave it for its own owner.
            }
        }

        return cultures;
    }

    private static string ReadCatalog(string cultureName, string resourceName)
    {
        using var stream = typeof(TranslationSettingsText).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new TranslationLocalizationException($"embedded catalog '{cultureName}' is missing");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
