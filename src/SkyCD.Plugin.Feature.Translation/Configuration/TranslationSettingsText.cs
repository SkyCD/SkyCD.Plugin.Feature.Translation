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

    public const string TestProvider = "window.options.test_provider";
    public const string TestUsage = "window.options.test_usage";
    public const string TestRunning = "window.options.test_running";
    public const string TestResultTitle = "window.options.test_result_title";
    public const string TestSucceeded = "window.options.test_succeeded";
    public const string TestMissingKey = "window.options.test_missing_key";
    public const string TestRejected = "window.options.test_rejected";
    public const string TestQuota = "window.options.test_quota";
    public const string TestNetwork = "window.options.test_network";
    public const string TestTimeout = "window.options.test_timeout";
    public const string TestUnavailable = "message.options.test_unavailable";
    public const string TestFailed = "message.options.test_failed";
    public const string TestAgentStart = "window.options.test_agent_start";
    public const string TestAuthenticationRequired = "message.options.test_authentication_required";
    public const string TestEmptyResult = "window.options.test_empty_result";
}
