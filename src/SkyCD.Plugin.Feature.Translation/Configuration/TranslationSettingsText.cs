using SkyCD.Plugin.Feature.Translation.Contracts;
using SkyCD.SDK.Localization;
using SkyCD.UI.Localization;

namespace SkyCD.Plugin.Feature.Translation.Configuration;

internal static class TranslationSettingsText
{
    /// <summary>Translation namespace for this plugin, derived like the host registry derives it.</summary>
    internal static readonly string Namespace = TranslationNamespace.FromAssemblyName(
        typeof(TranslationSettingsText).Assembly.GetName().Name, ITranslator.ProviderId);

    /// <summary>Short-key lookups in <see cref="Namespace"/>.</summary>
    internal static readonly ILocalizationScope Text = LocalizationService.Current.ForNamespace(Namespace);

    public const string Title = "ui.Title";
    public const string Provider = "ui.Provider";
    public const string ApiKey = "ui.ApiKey";
    public const string Region = "ui.Region";
    public const string GoogleSetup = "ui.GoogleSetup";
    public const string GoogleSetupLink = "ui.GoogleSetupLink";
    public const string GoogleWebSetup = "ui.GoogleWebSetup";
    public const string DeepLFreeSetup = "ui.DeepLFreeSetup";
    public const string DeepLProSetup = "ui.DeepLProSetup";
    public const string DeepLSetupLink = "ui.DeepLSetupLink";
    public const string AzureSetup = "ui.AzureSetup";
    public const string AzureSetupLink = "ui.AzureSetupLink";
    public const string UnavailableAi = "ui.UnavailableAi";
    public const string UnavailableAiSetup = "ui.UnavailableAiSetup";
    public const string AiBackendSetup = "ui.AiBackendSetup";

    public const string TestProvider = "ui.TestProvider";
    public const string TestUsage = "ui.TestUsage";
    public const string TestRunning = "ui.TestRunning";
    public const string TestResultTitle = "ui.TestResultTitle";
    public const string TestSucceeded = "ui.TestSucceeded";
    public const string TestMissingKey = "ui.TestMissingKey";
    public const string TestRejected = "ui.TestRejected";
    public const string TestQuota = "ui.TestQuota";
    public const string TestNetwork = "ui.TestNetwork";
    public const string TestTimeout = "ui.TestTimeout";
    public const string TestUnavailable = "ui.TestUnavailable";
    public const string TestFailed = "ui.TestFailed";
    public const string TestAgentStart = "ui.TestAgentStart";
    public const string TestAuthenticationRequired = "ui.TestAuthenticationRequired";
    public const string TestEmptyResult = "ui.TestEmptyResult";
}
