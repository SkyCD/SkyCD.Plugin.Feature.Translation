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
    public const string ApiKey = "window.general.api_key";
    public const string Region = "window.general.region";
    public const string GoogleSetup = "window.general.google_setup";
    public const string GoogleSetupLink = "window.general.google_setup_link";
    public const string GoogleWebSetup = "window.general.google_web_setup";
    public const string DeepLFreeSetup = "window.general.deep_l_free_setup";
    public const string DeepLProSetup = "window.general.deep_l_pro_setup";
    public const string DeepLSetupLink = "window.general.deep_l_setup_link";
    public const string AzureSetup = "window.general.azure_setup";
    public const string AzureSetupLink = "window.general.azure_setup_link";
    public const string UnavailableAi = "window.general.unavailable_ai";
    public const string UnavailableAiSetup = "window.general.unavailable_ai_setup";
    public const string AiBackendSetup = "window.general.ai_backend_setup";

    public const string TestProvider = "window.general.test_provider";
    public const string TestUsage = "window.general.test_usage";
    public const string TestRunning = "window.general.test_running";
    public const string TestResultTitle = "window.general.test_result_title";
    public const string TestSucceeded = "window.general.test_succeeded";
    public const string TestMissingKey = "window.general.test_missing_key";
    public const string TestRejected = "window.general.test_rejected";
    public const string TestQuota = "window.general.test_quota";
    public const string TestNetwork = "window.general.test_network";
    public const string TestTimeout = "window.general.test_timeout";
    public const string TestUnavailable = "message.general.test_unavailable";
    public const string TestFailed = "message.general.test_failed";
    public const string TestAgentStart = "window.general.test_agent_start";
    public const string TestAuthenticationRequired = "message.general.test_authentication_required";
    public const string TestEmptyResult = "window.general.test_empty_result";
}
