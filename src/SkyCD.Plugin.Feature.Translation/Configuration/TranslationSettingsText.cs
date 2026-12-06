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

    public const string Title = "window.general.title";
    public const string Provider = "window.general.provider";
    public const string ApiKey = "window.general.apiKey";
    public const string Region = "window.general.region";
    public const string GoogleSetup = "window.general.googleSetup";
    public const string GoogleSetupLink = "window.general.googleSetupLink";
    public const string GoogleWebSetup = "window.general.googleWebSetup";
    public const string DeepLFreeSetup = "window.general.deepLFreeSetup";
    public const string DeepLProSetup = "window.general.deepLProSetup";
    public const string DeepLSetupLink = "window.general.deepLSetupLink";
    public const string AzureSetup = "window.general.azureSetup";
    public const string AzureSetupLink = "window.general.azureSetupLink";
    public const string UnavailableAi = "window.general.unavailableAi";
    public const string UnavailableAiSetup = "window.general.unavailableAiSetup";
    public const string AiBackendSetup = "window.general.aiBackendSetup";

    public const string TestProvider = "window.general.testProvider";
    public const string TestUsage = "window.general.testUsage";
    public const string TestRunning = "window.general.testRunning";
    public const string TestResultTitle = "window.general.testResultTitle";
    public const string TestSucceeded = "window.general.testSucceeded";
    public const string TestMissingKey = "window.general.testMissingKey";
    public const string TestRejected = "window.general.testRejected";
    public const string TestQuota = "window.general.testQuota";
    public const string TestNetwork = "window.general.testNetwork";
    public const string TestTimeout = "window.general.testTimeout";
    public const string TestUnavailable = "message.general.testUnavailable";
    public const string TestFailed = "message.general.testFailed";
    public const string TestAgentStart = "window.general.testAgentStart";
    public const string TestAuthenticationRequired = "message.general.testAuthenticationRequired";
    public const string TestEmptyResult = "window.general.testEmptyResult";
}
