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

    public const string Title = "window.options.title";
    public const string Provider = "window.options.provider";
    public const string ApiKey = "window.options.api_key";
    public const string Region = "window.options.region";
    public const string GoogleSetup = "window.options.google_setup";
    public const string GoogleSetupLink = "window.options.google_setup_link";
    public const string GoogleWebSetup = "window.options.google_web_setup";
    public const string DeepLFreeSetup = "window.options.deep_l_free_setup";
    public const string DeepLProSetup = "window.options.deep_l_pro_setup";
    public const string DeepLSetupLink = "window.options.deep_l_setup_link";
    public const string AzureSetup = "window.options.azure_setup";
    public const string AzureSetupLink = "window.options.azure_setup_link";
    public const string UnavailableAi = "window.options.unavailable_ai";
    public const string UnavailableAiSetup = "window.options.unavailable_ai_setup";
    public const string AiBackendSetup = "window.options.ai_backend_setup";

    public const string TestProvider = "window.options.test.button";
    public const string TestUsage = "window.options.test.hint";
    public const string TestRunning = "window.options.test.action";
    public const string TestResultTitle = "dialog.test.title";
    public const string TestSucceeded = "message.test.succeeded";
    public const string TestMissingKey = "message.test.missing_key";
    public const string TestRejected = "message.test.rejected";
    public const string TestQuota = "message.test.quota";
    public const string TestNetwork = "message.test.network";
    public const string TestTimeout = "message.test.timeout";
    public const string TestUnavailable = "message.test.unavailable";
    public const string TestFailed = "message.test.failed";
    public const string TestAgentStart = "message.test.agent_start";
    public const string TestAuthenticationRequired = "message.test.authentication_required";
    public const string TestEmptyResult = "message.test.empty_result";
}
